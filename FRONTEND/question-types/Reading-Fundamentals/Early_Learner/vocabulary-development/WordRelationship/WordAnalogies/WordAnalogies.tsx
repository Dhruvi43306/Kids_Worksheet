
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

export default function WordAnalogies({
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
        <div className="wa-ui-container">
            {/* <div className="wa-ui-header">
                <span className="wa-ui-icon">🔗</span>
                <div>
                    <h3>Word Analogies</h3>
                    <p>Discover how two pairs of words are connected.</p>
                </div>
            </div> */}

            <div className="wa-ui-question-card">
                <span className="wa-ui-question-number">
                    Question {question.questionNumber}
                </span>

                <p>{payload.Question ?? question.questionText}</p>
            </div>

            {payload.Relationship && (
                <div className="wa-ui-relationship">
                    <span className="wa-ui-section-icon">🧠</span>
                    <div>
                        <strong>Understand the relationship</strong>
                        <p>{payload.Relationship}</p>
                    </div>
                </div>
            )}

            {/* {payload.Hint && (
                <div className="wa-ui-hint">
                    <span>💡 Hint</span>
                    <p>{payload.Hint}</p>
                </div>
            )} */}

            <div className="wa-ui-options-section">
                <h4>Choose the missing word</h4>

                <div className="wa-ui-options">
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
                                className={`wa-ui-option ${
                                    selected ? "wa-ui-option-selected" : ""
                                } ${
                                    showAnswers && correct
                                        ? "wa-ui-option-correct"
                                        : ""
                                }`}
                                onClick={() => onAnswerChange(option)}
                            >
                                <span className="wa-ui-option-letter">
                                    {String.fromCharCode(65 + index)}
                                </span>
                                <span>{option}</span>
                            </button>
                        );
                    })}
                </div>
            </div>

            {showAnswers && (
                <div className={`wa-ui-feedback ${
                    isCorrect
                        ? "wa-ui-feedback-correct"
                        : "wa-ui-feedback-wrong"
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
