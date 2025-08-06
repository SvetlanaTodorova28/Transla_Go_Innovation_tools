//
//  AudioPlaybackManager.swift
//  TranslaGoWatch Watch App
//
//  Created by Svetlana Todorova on 18/05/2025.
//

import Foundation
import AVFoundation

class AudioPlaybackManager: NSObject, ObservableObject {
    private var audioPlayer: AVAudioPlayer?

    func playLocalAudio(from url: URL) {
        print("🎧 Attempting to play audio from: \(url)")

        // 📢 Audio session configureren
        let session = AVAudioSession.sharedInstance()
        do {
            try session.setCategory(.playback, mode: .default)
            try session.setActive(true, options: .notifyOthersOnDeactivation)
        } catch {
            print("⚠️ Failed to set up AVAudioSession: \(error.localizedDescription)")
            return
        }

        // 🛑 Stop vorige audio indien nodig
        if audioPlayer?.isPlaying == true {
            audioPlayer?.stop()
        }

        do {
            audioPlayer = try AVAudioPlayer(contentsOf: url)
            audioPlayer?.prepareToPlay()
            audioPlayer?.play()
            print("🔊 Now playing: \(url.lastPathComponent)")
        } catch {
            print("❌ Failed to initialize audio player: \(error.localizedDescription)")
            return
        }

        // ⏳ Verwijder bestand na 2 minuten
        DispatchQueue.main.asyncAfter(deadline: .now() + 120) {
            if FileManager.default.fileExists(atPath: url.path) {
                do {
                    try FileManager.default.removeItem(at: url)
                    print("🧹 Deleted audio file: \(url.lastPathComponent)")
                } catch {
                    print("⚠️ Could not delete file: \(error.localizedDescription)")
                }
            } else {
                print("ℹ️ File already deleted or moved.")
            }
        }
    }
}
