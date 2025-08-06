//
//  Constants.swift
//  TranslaGoWatch
//
//  Created by Svetlana Todorova on 03/05/2025.
//


struct Constants {
    static let apiBaseUrl = "https://api-translago.ngrok.io"
    static let recognizeWithLocationUrl = "\(apiBaseUrl)/api/translate/recognize-audio"
    static let translateTextUrl = "\(apiBaseUrl)/api/translate/translate-text"
    static let suggestedLanguagesUrl = "\(apiBaseUrl)/api/language/official"
    static let textToSpeechUrl = "\(apiBaseUrl)/api/translate/text-to-speech"
}
