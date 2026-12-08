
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

export default function FindTheHiddenWord({
    question,
    data,
    showAnswers,
    userAnswer,
    onAnswerChange,
    correctAnswers
}: QuestionRendererProps) {
    const payload = data as Payload;

    const gridLetters = (payload.Word ?? "")
        .replace(/\s/g, "")
        .split("");

    const selectedAnswer = String(userAnswer ?? "");

    const isCorrect = answerMatches(
        selectedAnswer,
        correctAnswers ?? []
    );

    return (
        <div className="fhw-ui-container">
                {/* <div className="fhw-ui-header">
                    <span className="fhw-ui-icon">🔎</span>
                    <div>
                        <h3>Find the Hidden Word</h3>
                        <p>Look carefully at the letters and discover the word!</p>
                    </div>
                </div> */}

            <div className="fhw-ui-question">
                <span className="fhw-ui-question-number">
                    Question {question.questionNumber}
                </span>
                <p>{payload.Question ?? question.questionText}</p>
            </div>

            {/* {payload.Clue && (
                <div className="fhw-ui-clue">
                    <span>💡 Clue</span>
                    <p>{payload.Clue}</p>
                </div>
            )} */}

            <div className="fhw-ui-grid-wrapper">
                <div className="fhw-ui-grid">
                    {gridLetters.map((letter, index) => (
                        <div
                            key={index}
                            className="fhw-ui-grid-letter"
                        >
                            {letter}
                        </div>
                    ))}
                </div>
            </div>

            {payload.Options && payload.Options.length > 0 && (
                <div className="fhw-ui-options-section">
                    <h4>Choose the hidden word</h4>

                    <div className="fhw-ui-options">
                        {payload.Options.map((option, index) => {
                            const selected = selectedAnswer === option;

                            return (
                                <button
                                    key={`${option}-${index}`}
                                    type="button"
                                    className={`fhw-ui-option ${
                                        selected ? "fhw-ui-option-selected" : ""
                                    } ${
                                        showAnswers &&
                                        answerMatches(option, correctAnswers ?? [])
                                            ? "fhw-ui-option-correct"
                                            : ""
                                    }`}
                                    onClick={() => onAnswerChange(option)}
                                >
                                    {option}
                                </button>
                            );
                        })}
                    </div>
                </div>
            )}

            {/* {payload.Hint && (
                <div className="fhw-ui-hint">
                    <span>🌟 Hint</span>
                    <p>{payload.Hint}</p>
                </div>
            )} */}

            {showAnswers && (
                <div className={`fhw-ui-feedback ${
                    isCorrect ? "fhw-ui-feedback-correct" : "fhw-ui-feedback-wrong"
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
