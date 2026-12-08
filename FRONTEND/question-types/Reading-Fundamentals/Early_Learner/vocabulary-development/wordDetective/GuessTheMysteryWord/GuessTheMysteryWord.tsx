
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

export default function GuessTheMysteryWord({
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
        <div className="gmw-ui-container">
            {/* <div className="gmw-ui-header">
                <span className="gmw-ui-icon">🕵️</span>
                <div>
                    <h3>Guess the Mystery Word</h3>
                    <p>Become a word detective and solve the mystery!</p>
                </div>
            </div> */}

            <div className="gmw-ui-question">
                <span className="gmw-ui-question-number">
                    Question {question.questionNumber}
                </span>
                <p>{payload.Question ?? question.questionText}</p>
            </div>

            <div className="gmw-ui-mystery-card">
                <div className="gmw-ui-mystery-icon">❓</div>
                <span className="gmw-ui-mystery-label">
                    MYSTERY CLUE
                </span>
                <p>{payload.Clue ?? "Read the clues and guess the word."}</p>
            </div>
{/* 
            {payload.Hint && (
                <div className="gmw-ui-hint">
                    <span>💡 Need a hint?</span>
                    <p>{payload.Hint}</p>
                </div>
            )} */}

            <div className="gmw-ui-options-section">
                <h4>What is the mystery word?</h4>

                <div className="gmw-ui-options">
                    {(payload.Options ?? []).map((option, index) => {
                        const selected = selectedAnswer === option;

                        return (
                            <button
                                key={`${option}-${index}`}
                                type="button"
                                className={`gmw-ui-option ${
                                    selected ? "gmw-ui-option-selected" : ""
                                } ${
                                    showAnswers &&
                                    answerMatches(option, correctAnswers ?? [])
                                        ? "gmw-ui-option-correct"
                                        : ""
                                }`}
                                onClick={() => onAnswerChange(option)}
                            >
                                <span className="gmw-ui-option-number">
                                    {index + 1}
                                </span>
                                <span>{option}</span>
                            </button>
                        );
                    })}
                </div>
            </div>

            {showAnswers && (
                <div className={`gmw-ui-feedback ${
                    isCorrect ? "gmw-ui-feedback-correct" : "gmw-ui-feedback-wrong"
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
