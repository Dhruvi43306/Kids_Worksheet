
"use client";

import React from "react";
import type { QuestionRendererProps } from "@/renderer/QuestionRendererTypes";
import "@/styles/worksheet.css";

type Payload = {
    QuestionKind?: string;
    Story?: string;
    CharacterName?: string;
    Question?: string;
    Options?: string[];
};

const answerMatches = (
    value: string,
    correctAnswers: string[]
): boolean => {
    return correctAnswers.some(
        answer => answer.trim().toLowerCase() === value.trim().toLowerCase()
    );
};

export default function CharacterFeelings({
    question,
    data,
    showAnswers,
    userAnswer,
    onAnswerChange,
    correctAnswers
}: QuestionRendererProps) {
    const payload = data as Payload;
    const options = payload?.Options ?? [];

    const isCorrect = answerMatches(
        String(userAnswer ?? ""),
        correctAnswers
    );

    return (
        <div className="cf-ui-container">
            {/* <div className="cf-ui-heading">
                <span className="cf-ui-icon">😊</span>
                <div>
                    <h3>Character Feelings</h3>
                    <p>Read the story and understand how the character feels.</p>
                </div>
            </div> */}

            <div className="cf-ui-story">
                <div className="cf-ui-story-label">📖 Read the story</div>
                <p>{payload?.Story || question.questionText}</p>
            </div>

            {/* {payload?.CharacterName && (
                <div className="cf-ui-character">
                    <span className="cf-ui-character-icon">👦</span>
                    <span>Think about {payload.CharacterName}.</span>
                </div>
            )} */}

            <div className="cf-ui-question">
                <span className="cf-ui-question-number">
                    Question {question.questionNumber}
                </span>
                <h4>{payload?.Question || question.questionText}</h4>
            </div>

            <div className="cf-ui-options">
                {options.map((option, index) => {
                    const selected = String(userAnswer ?? "") === option;
                    const correct = answerMatches(option, correctAnswers);

                    return (
                        <button
                            type="button"
                            key={`${option}-${index}`}
                            className={[
                                "cf-ui-option",
                                selected ? "cf-ui-option-selected" : "",
                                showAnswers && correct ? "cf-ui-option-correct" : "",
                                showAnswers && selected && !correct ? "cf-ui-option-wrong" : ""
                            ].filter(Boolean).join(" ")}
                            onClick={() => onAnswerChange(option)}
                        >
                            <span className="cf-ui-option-letter">
                                {String.fromCharCode(65 + index)}
                            </span>

                            <span>{option}</span>

                            {showAnswers && correct && (
                                <span className="cf-ui-result-icon">✓</span>
                            )}

                            {showAnswers && selected && !correct && (
                                <span className="cf-ui-result-icon">✕</span>
                            )}
                        </button>
                    );
                })}
            </div>

            {showAnswers && (
                <div className={`cf-ui-feedback ${
                    isCorrect
                        ? "cf-ui-feedback-correct"
                        : "cf-ui-feedback-wrong"
                }`}>
                    {isCorrect
                        ? "Wonderful! You understood the character's feelings."
                        : "Look at the story again and learn the correct feeling."}

                    <div>
                        **Correct answer:** {correctAnswers[0] ?? ""}
                    </div>
                </div>
            )}
        </div>
    );
}
