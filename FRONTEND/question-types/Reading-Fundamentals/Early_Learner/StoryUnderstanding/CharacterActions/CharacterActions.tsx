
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

export default function CharacterActions({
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
        <div className="ca-ui-container">
            {/* <div className="ca-ui-heading">
                <span className="ca-ui-icon">🧩</span>
                <div>
                    <h3>Character Actions</h3>
                    <p>Read carefully and find out what the character did.</p>
                </div>
            </div> */}

            <div className="ca-ui-story">
                <div className="ca-ui-story-label">📚 Story time</div>
                <p>{payload?.Story || question.questionText}</p>
            </div>

            {payload?.CharacterName && (
                <div className="ca-ui-character">
                    <span className="ca-ui-person">🧒</span>
                    <span>Focus on {payload.CharacterName}'s actions.</span>
                </div>
            )}

            <div className="ca-ui-question">
                <span className="ca-ui-question-number">
                    Question {question.questionNumber}
                </span>
                <h4>{payload?.Question || question.questionText}</h4>
            </div>

            <div className="ca-ui-options">
                {options.map((option, index) => {
                    const selected = String(userAnswer ?? "") === option;
                    const correct = answerMatches(option, correctAnswers);

                    return (
                        <button
                            type="button"
                            key={`${option}-${index}`}
                            className={[
                                "ca-ui-option",
                                selected ? "ca-ui-option-selected" : "",
                                showAnswers && correct ? "ca-ui-option-correct" : "",
                                showAnswers && selected && !correct ? "ca-ui-option-wrong" : ""
                            ].filter(Boolean).join(" ")}
                            onClick={() => onAnswerChange(option)}
                        >
                            <span className="ca-ui-option-letter">
                                {String.fromCharCode(65 + index)}
                            </span>

                            <span className="ca-ui-option-text">
                                {option}
                            </span>

                            {showAnswers && correct && (
                                <span className="ca-ui-result-icon">✓</span>
                            )}

                            {showAnswers && selected && !correct && (
                                <span className="ca-ui-result-icon">✕</span>
                            )}
                        </button>
                    );
                })}
            </div>

            {showAnswers && (
                <div className={`ca-ui-feedback ${
                    isCorrect
                        ? "ca-ui-feedback-correct"
                        : "ca-ui-feedback-wrong"
                }`}>
                    <p>
                        {isCorrect
                            ? "Great observation! You found the character's action."
                            : "Read the story again to find what the character did."}
                    </p>

                    <div className="ca-ui-correct-answer">
                        <strong>Correct answer:</strong>{" "}
                        {correctAnswers[0] ?? ""}
                    </div>
                </div>
            )}
        </div>
    );
}
