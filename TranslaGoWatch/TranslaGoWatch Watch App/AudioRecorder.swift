//
//  AudioRecorder.swift
//  TranslaGoWatch
//
//  Created by Svetlana Todorova on 03/05/2025.
//


import Foundation
import AVFoundation

class AudioRecorder: NSObject, ObservableObject {
    private var audioRecorder: AVAudioRecorder?
    @Published var isRecording = false
    var recordedFileURL: URL?

    func startRecording() {
        let filename = UUID().uuidString + ".wav"
        let fileURL = FileManager.default.temporaryDirectory.appendingPathComponent(filename)

        let settings: [String: Any] = [
            AVFormatIDKey: Int(kAudioFormatLinearPCM),
            AVSampleRateKey: 16000,
            AVNumberOfChannelsKey: 1,
            AVLinearPCMBitDepthKey: 16,
            AVLinearPCMIsFloatKey: false,
            AVLinearPCMIsBigEndianKey: false  
        ]

        do {
            audioRecorder = try AVAudioRecorder(url: fileURL, settings: settings)
            audioRecorder?.delegate = self
            audioRecorder?.record()
            recordedFileURL = fileURL
            isRecording = true
            print("🎙️ Recording started at: \(fileURL)")
        } catch {
            print("❌ Failed to start recording: \(error)")
        }
    }


    func stopRecording() {
        audioRecorder?.stop()
        audioRecorder = nil
        isRecording = false
    }

}

extension AudioRecorder: AVAudioRecorderDelegate {
    func audioRecorderDidFinishRecording(_ recorder: AVAudioRecorder, successfully flag: Bool) {
        print("Recording finished: \(flag)")
    }
}
