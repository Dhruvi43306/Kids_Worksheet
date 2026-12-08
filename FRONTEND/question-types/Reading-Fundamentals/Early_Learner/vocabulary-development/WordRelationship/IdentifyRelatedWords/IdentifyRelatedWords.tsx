
"use client";

import React from "react";
import type { QuestionRendererProps } from "@/renderer/QuestionRendererTypes";
import "@/styles/worksheet.css";

type Payload = {
    QuestionKind?: string;
    Question?: string;
    Relationship?: string;
    Options?: string[];
    Hint?: string;
    Explanation?: string;
};

const answerMatches = (
    value: string,
    correctAnswers: string[]
): boolean =>
    correctAnswers.some(
        answer => answer.trim().toLowerCase() === value.trim().toLowerCase()
    );

export default function IdentifyRelatedWords({
    question,
    data,
    showAnswers,
    userAnswer,
    onAnswerChange,
    correctAnswers
}: QuestionRendererProps) {
    const payload = data as Payload;
    const selectedAnswer = String(userAnswer ?? "");

    const isCorrect = answerMatches(
        selectedAnswer,
        correctAnswers ?? []
    );

    return (
        <div className="irw-ui-container">
            {/* <div className="irw-ui-header">
                <span className="irw-ui-icon">🧠</span>
                <div>
                    <h3>Identify Related Words</h3>
                    <p>Find the word that belongs with the given clue.</p>
                </div>
            </div> */}

            <div className="irw-ui-question-card">
                <span className="irw-ui-question-number">
                    Question {question.questionNumber}
                </span>

                <p>{payload.Question ?? question.questionText}</p>
            </div>

            {payload.Relationship && (
                <div className="irw-ui-context-card">
                    <span className="irw-ui-context-icon">📚</span>
                    <div>
                        <strong>Think about the connection</strong>
                        <p>{payload.Relationship}</p>
                    </div>
                </div>
            )}

            {/* {payload.Hint && (
                <div className="irw-ui-hint">
                    <span>💡 Hint</span>
                    <p>{payload.Hint}</p>
                </div>
            )} */}

            <div className="irw-ui-options-section">
                <h4>Choose the related word</h4>

                <div className="irw-ui-options">
                    {(payload.Options ?? []).map((option, index) => {
                        const selected = selectedAnswer === option;
                        const correct = answerMatches(
                            option,
                            correctAnswers ?? []
                        );

                        return (
                            <button
                                key={`${option}-${index}`}
                                type="button"
                                className={`irw-ui-option ${
                                    selected ? "irw-ui-option-selected" : ""
                                } ${
                                    showAnswers && correct
                                        ? "irw-ui-option-correct"
                                        : ""
                                }`}
                                onClick={() => onAnswerChange(option)}
                            >
                                <span className="irw-ui-option-icon">
                                    {["🌟", "🎯", "✨", "🔍"][index % 4]}
                                </span>
                                <span>{option}</span>
                            </button>
                        );
                    })}
                </div>
            </div>

            {showAnswers && (
                <div className={`irw-ui-feedback ${
                    isCorrect
                        ? "irw-ui-feedback-correct"
                        : "irw-ui-feedback-wrong"
                }`}>
                    <strong>
                        Correct answer: {correctAnswers?.[0] ?? "Not available"}
                    </strong>

                    {payload.Explanation && <p>{payload.Explanation}</p>}
                </div>
            )}
        </div>
    );
}
