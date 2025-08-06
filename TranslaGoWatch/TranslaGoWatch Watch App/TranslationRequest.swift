//
//  TranslationRequest.swift
//  TranslaGoWatch
//
//  Created by Svetlana Todorova on 04/05/2025.
//

struct TranslationRequest: Codable {
    let text: String
    let toLanguage: String

    enum CodingKeys: String, CodingKey {
        case text = "OriginalText"
        case toLanguage = "ToLanguageCode"
    }
}

