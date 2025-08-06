import SwiftUI
import AVFoundation

struct ContentView: View {
    @StateObject private var recorder = AudioRecorder()
    @StateObject private var locationManager = LocationManager()
    @StateObject private var audioPlayerManager = AudioPlaybackManager()
    @State private var isUploading = false
    @State private var result: TranslateAudioResponse?
    @State private var selectedLanguage: LanguageDto?
    @State private var errorMessage: String?
    @State private var isTranslating = false
    @State private var suggestedLanguages: [LanguageDto] = []

    var body: some View {
        ZStack {
            Color.orange.ignoresSafeArea()

            ScrollView {
                VStack(spacing: 12) {
                    // Start/Stop Recording
                    Button(action: {
                        if recorder.isRecording {
                            recorder.stopRecording()
                            if let url = recorder.recordedFileURL {
                                uploadAudio(url)
                            }
                        } else {
                            recorder.startRecording()
                            result = nil
                            errorMessage = nil
                            selectedLanguage = nil
                        }
                    }) {
                        Text(LocalizedStringKey(recorder.isRecording ? "Listening..." : "Start Speaking"))
                            .frame(maxWidth: .infinity)
                            .padding()
                            .background(recorder.isRecording ? Color.red : Color.blue)
                            .foregroundColor(.white)
                            .cornerRadius(10)
                    }
                    .buttonStyle(.plain)
                    .padding(.horizontal)

                    if isUploading {
                        ProgressView(LocalizedStringKey("Uploading..."))
                            .padding()
                    }

                    if let result = result {
                        VStack(alignment: .leading, spacing: 6) {
                            Text(result.originalText)
                            Text(LocalizedStringKey("Detected:")) + Text(" \(result.detectedLanguage)")

                            if !suggestedLanguages.isEmpty {
                                Picker(LocalizedStringKey("Choose Language"), selection: $selectedLanguage) {
                                    ForEach(suggestedLanguages) { lang in
                                        Text(lang.name).tag(Optional(lang))
                                    }
                                }
                                .pickerStyle(.navigationLink)
                                .padding(.top)
                            }

                            if let selected = selectedLanguage {
                                Button(action: {
                                    translate(text: result.originalText, to: selected)
                                }) {
                                    Text(LocalizedStringKey("Translate"))
                                        .frame(maxWidth: .infinity)
                                        .padding()
                                        .background(Color.green)
                                        .foregroundColor(.white)
                                        .cornerRadius(10)
                                }
                                .buttonStyle(.plain)
                                .padding(.horizontal)
                            }

                            if let translated = result.translatedText {
                                Text(translated)
                            }

                            if isTranslating {
                                ProgressView(LocalizedStringKey("Translating..."))
                            }

                            if let translated = result.translatedText, let lang = selectedLanguage {
                                Button(action: {
                                    TranslationService.requestSpeech(for: translated, languageCode: lang.code) { result in
                                        DispatchQueue.main.async {
                                            switch result {
                                            case .success(let fileUrl):
                                                print("✅ Received TTS audio URL: \(fileUrl)")
                                                audioPlayerManager.playLocalAudio(from: fileUrl)
                                            case .failure(let error):
                                                print("❌ TTS failed with error: \(error)")
                                                errorMessage = String(format: NSLocalizedString("TTS failed: %@", comment: ""), error.localizedDescription)
                                            }
                                        }
                                    }
                                }) {
                                    Text(LocalizedStringKey("Listen"))
                                        .frame(maxWidth: .infinity)
                                        .padding()
                                        .background(Color.purple)
                                        .foregroundColor(.white)
                                        .cornerRadius(10)
                                }
                                .buttonStyle(.plain)
                                .padding(.horizontal)
                            }
                        }
                        .padding(.top)
                    }

                    if let error = errorMessage {
                        Text("\(NSLocalizedString("Error", comment: "")): \(error)")
                            .foregroundColor(.red)
                            .padding(.top)
                    }
                }
                .padding()
            }
        }
        .onReceive(locationManager.$location.compactMap { $0 }) { coord in
            fetchOfficialLanguages(lat: coord.latitude, lon: coord.longitude)
        }
    }

    private func fetchOfficialLanguages(lat: Double, lon: Double) {
        TranslationService.fetchSuggestedLanguages(lat: lat, lon: lon) { langs in
            DispatchQueue.main.async {
                suggestedLanguages = langs
                if selectedLanguage == nil {
                    selectedLanguage = langs.first
                }
            }
        }
    }

    private func uploadAudio(_ fileURL: URL) {
        isUploading = true
        errorMessage = nil
        result = nil

        guard let coord = locationManager.location else {
            errorMessage = NSLocalizedString("Location not available.", comment: "")
            isUploading = false
            return
        }

        TranslationService.uploadAudio(
            fileURL: fileURL,
            latitude: coord.latitude,
            longitude: coord.longitude
        ) { response in
            DispatchQueue.main.async {
                isUploading = false
                switch response {
                case .success(let data):
                    result = data
                case .failure(let error):
                    switch error {
                    case .uploadFailed(let reason):
                        errorMessage = String(format: NSLocalizedString("Upload failed: %@", comment: ""), reason)
                    case .invalidResponse:
                        errorMessage = NSLocalizedString("We couldn't understand your speech. Try speaking more clearly, or use your iPhone for better recording quality.", comment: "")
                    }
                }
            }
        }
    }

    private func translate(text: String, to targetLanguage: LanguageDto) {
        isTranslating = true

        TranslationService.translateText(text, to: targetLanguage.code) { response in
            DispatchQueue.main.async {
                isTranslating = false
                switch response {
                case .success(let translation):
                    if let current = result {
                        result = TranslateAudioResponse(
                            originalText: current.originalText,
                            detectedLanguage: current.detectedLanguage,
                            suggestedLanguages: current.suggestedLanguages,
                            translatedText: translation
                        )
                    }
                case .failure(let error):
                    errorMessage = String(format: NSLocalizedString("Translation failed: %@", comment: ""), error.localizedDescription)
                }
            }
        }
    }
}
