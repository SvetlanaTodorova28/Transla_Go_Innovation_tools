//
//  TranslateAudioResponse 2.swift
//  TranslaGoWatch
//
//  Created by Svetlana Todorova on 03/05/2025.
//


import Foundation

struct TranslateAudioResponse: Codable {
    let originalText: String
    let detectedLanguage: String
    let suggestedLanguages: [LanguageDto]?
    var translatedText: String?

    enum CodingKeys: String, CodingKey {
        case originalText = "text"
        case detectedLanguage = "language"
        case suggestedLanguages
        case translatedText
    }
}


struct LanguageDto: Codable, Identifiable, Hashable {
    var id: String { code }
    let code: String
    let name: String
}
