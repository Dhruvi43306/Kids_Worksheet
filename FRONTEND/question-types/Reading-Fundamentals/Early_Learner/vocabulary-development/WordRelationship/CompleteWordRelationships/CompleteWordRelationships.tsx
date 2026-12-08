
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

export default function CompleteWordRelationships({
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
        <div className="cwr-ui-container">
            {/* <div className="cwr-ui-header">
                <span className="cwr-ui-icon">🧩</span>
                <div>
                    <h3>Complete Word Relationships</h3>
                    <p>Find the missing word to complete the relationship.</p>
                </div>
            </div> */}

            <div className="cwr-ui-question-card">
                <span className="cwr-ui-question-number">
                    Question {question.questionNumber}
                </span>

                <div className="cwr-ui-question">
                    {payload.Question ?? question.questionText}
                </div>
            </div>

            {/* {payload.Relationship && (
                <div className="cwr-ui-relationship">
                    <span>🔗</span>
                    <div>
                        <strong>Word relationship</strong>
                        <p>{payload.Relationship}</p>
                    </div>
                </div>
            )} */}

            {payload.Hint && (
                <div className="cwr-ui-hint">
                    <span>💡 Hint</span>
                    <p>{payload.Hint}</p>
                </div>
            )}

            <div className="cwr-ui-options-section">
                <h4>Select the missing word</h4>

                <div className="cwr-ui-options">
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
                                className={`cwr-ui-option ${
                                    selected ? "cwr-ui-option-selected" : ""
                                } ${
                                    showAnswers && correct
                                        ? "cwr-ui-option-correct"
                                        : ""
                                }`}
                                onClick={() => onAnswerChange(option)}
                            >
                                <span className="cwr-ui-option-number">
                                    {index + 1}
                                </span>
                                <span>{option}</span>
                            </button>
                        );
                    })}
                </div>
            </div>

            {showAnswers && (
                <div className={`cwr-ui-feedback ${
                    isCorrect
                        ? "cwr-ui-feedback-correct"
                        : "cwr-ui-feedback-wrong"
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
