import Foundation
import CoreLocation

class TranslationService {
    
    static func fetchSuggestedLanguages(lat: Double, lon: Double, completion: @escaping ([LanguageDto]) -> Void) {
        guard let url = URL(string: "\(Constants.suggestedLanguagesUrl)?lat=\(lat)&lon=\(lon)") else {
            print("Invalid URL")
            completion([])
            return
        }

        URLSession.shared.dataTask(with: url) { data, response, error in
            guard let httpResponse = response as? HTTPURLResponse,
                  httpResponse.statusCode == 200,
                  let data = data, error == nil else {
                print("🌐 Request failed or invalid response")
                print("🧾 Response: \(String(describing: response))")

                completion([])
                return
            }

            do {
                let decoded = try JSONDecoder().decode([LanguageDto].self, from: data)
                print("✅ Suggested languages: \(decoded)")
                completion(decoded)
            } catch {
                print("❌ Failed to decode suggested languages response: \(error)")
                print("Raw: \(String(data: data, encoding: .utf8) ?? "")")
                completion([])
            }
        }.resume()
    }



    static func uploadAudio(fileURL: URL, latitude: Double, longitude: Double, completion: @escaping (Result<TranslateAudioResponse, TranslationError>) -> Void) {
        let boundary = UUID().uuidString
        var request = URLRequest(url: URL(string: Constants.recognizeWithLocationUrl)!)
        request.httpMethod = "POST"
        request.setValue("multipart/form-data; boundary=\(boundary)", forHTTPHeaderField: "Content-Type")

        var data = Data()

        // Audio file
        if let fileData = try? Data(contentsOf: fileURL) {
            data.append("--\(boundary)\r\n")
            data.append("Content-Disposition: form-data; name=\"audio\"; filename=\"\(fileURL.lastPathComponent)\"\r\n")
            data.append("Content-Type: audio/wav\r\n\r\n")
            data.append(fileData)
            data.append("\r\n")
        }

        data.append("--\(boundary)--\r\n")
        request.httpBody = data

        URLSession.shared.dataTask(with: request) { data, response, error in
            if let error = error {
                completion(.failure(.uploadFailed(error.localizedDescription)))
                return
            }

            guard let data = data else {
                completion(.failure(.uploadFailed("No data received")))
                return
            }

            do {
                let decoded = try JSONDecoder().decode(TranslateAudioResponse.self, from: data)
                completion(.success(decoded))
            } catch {
                print("❌ Decode error: \(error)")
                print("Raw response: \(String(data: data, encoding: .utf8) ?? "")")
                completion(.failure(.invalidResponse))
            }
        }.resume()
    }


    static func translateText(_ text: String, to targetLanguage: String, completion: @escaping (Result<String, TranslationError>) -> Void) {
        var request = URLRequest(url: URL(string: Constants.translateTextUrl)!)
        request.httpMethod = "POST"
        request.setValue("application/json", forHTTPHeaderField: "Content-Type")

        let body = TranslationRequest(text: text, toLanguage: targetLanguage)

        guard let jsonData = try? JSONEncoder().encode(body) else {
            print("❌ Failed to encode translation request.")
            completion(.failure(.uploadFailed("Failed to encode translation request")))
            return
        }

        request.httpBody = jsonData
        print("🔠 Sending translation request for text: \(text)")

        URLSession.shared.dataTask(with: request) { data, response, error in
            if let error = error {
                print("❌ Request failed with error: \(error.localizedDescription)")
                completion(.failure(.uploadFailed(error.localizedDescription)))
                return
            }

            guard let data = data else {
                print("❌ No data received from translation API.")
                completion(.failure(.uploadFailed("No data received")))
                return
            }

            if let decoded = try? JSONDecoder().decode(TranslateTextResponse.self, from: data) {
                print("✅ Translated: \(decoded.translatedText)")
                completion(.success(decoded.translatedText))
            } else {
                print("❌ Failed to decode translation response")
                print("Raw response: \(String(data: data, encoding: .utf8) ?? "nil")")
                completion(.failure(.invalidResponse))
            }
        }.resume()
    }
    static func requestSpeech(for text: String, languageCode: String, completion: @escaping (Result<URL, TranslationError>) -> Void) {
        guard let url = URL(string: Constants.textToSpeechUrl) else {
            completion(.failure(.uploadFailed("Invalid TTS URL")))
            return
        }

        let payload: [String: String] = [
            "Text": text,
            "Language": languageCode
        ]

        guard let jsonData = try? JSONEncoder().encode(payload) else {
            completion(.failure(.uploadFailed("Failed to encode TTS payload")))
            return
        }

        var request = URLRequest(url: url)
        request.httpMethod = "POST"
        request.setValue("application/json", forHTTPHeaderField: "Content-Type")
        request.httpBody = jsonData

        URLSession.shared.dataTask(with: request) { data, response, error in
            if let error = error {
                completion(.failure(.uploadFailed(error.localizedDescription)))
                return
            }

            guard let data = data else {
                completion(.failure(.uploadFailed("No data received from TTS")))
                return
            }

            do {
                let decoded = try JSONDecoder().decode(TextToSpeechResponse.self, from: data)
                let fileUrl = URL(string: Constants.apiBaseUrl + decoded.audioUrl)!

                // 👉 Download het audiobestand lokaal
                URLSession.shared.downloadTask(with: fileUrl) { tempUrl, _, downloadError in
                    if let downloadError = downloadError {
                        completion(.failure(.uploadFailed("Download failed: \(downloadError.localizedDescription)")))
                        return
                    }

                    guard let tempUrl = tempUrl else {
                        completion(.failure(.uploadFailed("No file downloaded")))
                        return
                    }

                    let destination = FileManager.default.temporaryDirectory.appendingPathComponent(fileUrl.lastPathComponent)

                    do {
                        if FileManager.default.fileExists(atPath: destination.path) {
                            try FileManager.default.removeItem(at: destination)
                        }
                        try FileManager.default.copyItem(at: tempUrl, to: destination)
                        print("✅ Saved audio to: \(destination)")
                        completion(.success(destination))
                    } catch {
                        print("❌ File copy failed: \(error)")
                        completion(.failure(.uploadFailed("Failed to save audio locally")))
                    }
                }.resume()

            } catch {
                print("❌ TTS decode failed: \(error)")
                print("Raw response: \(String(data: data, encoding: .utf8) ?? "nil")")
                completion(.failure(.invalidResponse))
            }
        }.resume()
    }


}

enum TranslationError: Error {
    case uploadFailed(String)
    case invalidResponse
}

private extension Data {
    mutating func append(_ string: String) {
        if let data = string.data(using: .utf8) {
            append(data)
        }
    }
}
