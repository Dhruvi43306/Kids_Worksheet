
"use client";

import React from "react";
import type { QuestionRendererProps } from "@/renderer/QuestionRendererTypes";
import "@/styles/worksheet.css";

type Payload = {
    QuestionKind?: string;
    Word?: string;
    Clue?: string;
    Question?: string;
    Options?: string[];
    Hint?: string;
    Explanation?: string;
};

const answerMatches = (
    value: string,
    correctAnswers: string[]
): boolean =>
    correctAnswers.some(
        answer => answer.trim().toUpperCase() === value.trim().toUpperCase()
    );

export default function DecodeWordClues({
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
        <div className="dwc-ui-container">
            {/* <div className="dwc-ui-header">
                <span className="dwc-ui-icon">🧩</span>
                <div>
                    <h3>Decode Word Clues</h3>
                    <p>Read the clue carefully and discover the correct word.</p>
                </div>
            </div> */}

            <div className="dwc-ui-question">
                <span className="dwc-ui-question-number">
                    Question {question.questionNumber}
                </span>
                <p>{payload.Question ?? question.questionText}</p>
            </div>

            <div className="dwc-ui-clue-card">
                <div className="dwc-ui-clue-title">
                    <span>🔍</span>
                    <strong>Word Clue</strong>
                </div>
                <p>{payload.Clue ?? "Read the clue and find the word."}</p>
            </div>

            {/* {payload.Hint && (
                <div className="dwc-ui-hint">
                    <span>💡 Hint</span>
                    <p>{payload.Hint}</p>
                </div>
            )} */}

            <div className="dwc-ui-options-section">
                <h4>Which word matches the clue?</h4>

                <div className="dwc-ui-options">
                    {(payload.Options ?? []).map((option, index) => {
                        const selected = selectedAnswer === option;

                        return (
                            <button
                                key={`${option}-${index}`}
                                type="button"
                                className={`dwc-ui-option ${
                                    selected ? "dwc-ui-option-selected" : ""
                                } ${
                                    showAnswers &&
                                    answerMatches(option, correctAnswers ?? [])
                                        ? "dwc-ui-option-correct"
                                        : ""
                                }`}
                                onClick={() => onAnswerChange(option)}
                            >
                                <span className="dwc-ui-option-letter">
                                    {String.fromCharCode(65 + index)}
                                </span>
                                <span>{option}</span>
                            </button>
                        );
                    })}
                </div>
            </div>

            {showAnswers && (
                <div className={`dwc-ui-feedback ${
                    isCorrect ? "dwc-ui-feedback-correct" : "dwc-ui-feedback-wrong"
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
