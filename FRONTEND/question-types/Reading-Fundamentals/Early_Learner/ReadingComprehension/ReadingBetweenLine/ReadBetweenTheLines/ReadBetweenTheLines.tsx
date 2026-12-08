
"use client";

import React from "react";
import type { QuestionRendererProps } from "@/renderer/QuestionRendererTypes";
import "@/styles/worksheet.css";

type Payload = {
    QuestionKind?: string;
    Story?: string;
    Question?: string;
    Options?: string[];
    Clue?: string | null;
};

const answerMatches = (
    value: string,
    correctAnswers: string[]
): boolean =>
    correctAnswers.some(
        answer =>
            answer.trim().toLowerCase() === value.trim().toLowerCase()
    );

export default function ReadBetweenTheLines({
    question,
    data,
    showAnswers,
    userAnswer,
    onAnswerChange,
    correctAnswers
}: QuestionRendererProps) {
    const payload = data as Payload;
    const options = payload?.Options ?? [];
    const selectedAnswer = String(userAnswer ?? "");
    const isCorrect = answerMatches(selectedAnswer, correctAnswers);

    return (
        <div className="rbl-ui-container">
            {/* <div className="rbl-ui-heading">
                <span className="rbl-ui-icon">🕵️</span>
                <div>
                    <h3>Read Between the Lines</h3>
                    <p>Discover what the story suggests without saying directly.</p>
                </div>
            </div> */}

            <div className="rbl-ui-story">
                <div className="rbl-ui-story-label">📚 Read carefully</div>
                <p>{payload?.Story || question.questionText}</p>
            </div>

            {/* {payload?.Clue && (
                <div className="rbl-ui-clue">
                    <strong>🔎 Think about this clue</strong>
                    <p>{payload.Clue}</p>
                </div>
            )} */}

            <div className="rbl-ui-question">
                <span className="rbl-ui-question-number">
                    Question {question.questionNumber}
                </span>
                <h4>{payload?.Question || question.questionText}</h4>
            </div>

            <div className="rbl-ui-options">
                {options.map((option, index) => {
                    const selected = selectedAnswer === option;
                    const correct = answerMatches(option, correctAnswers);

                    return (
                        <button
                            type="button"
                            key={`${option}-${index}`}
                            className={[
                                "rbl-ui-option",
                                selected ? "rbl-ui-option-selected" : "",
                                showAnswers && correct ? "rbl-ui-option-correct" : "",
                                showAnswers && selected && !correct ? "rbl-ui-option-wrong" : ""
                            ].filter(Boolean).join(" ")}
                            onClick={() => onAnswerChange(option)}
                        >
                            <span className="rbl-ui-option-letter">
                                {String.fromCharCode(65 + index)}
                            </span>

                            <span className="rbl-ui-option-text">{option}</span>

                            {showAnswers && correct && (
                                <span className="rbl-ui-result-icon">✓</span>
                            )}

                            {showAnswers && selected && !correct && (
                                <span className="rbl-ui-result-icon">✕</span>
                            )}
                        </button>
                    );
                })}
            </div>

            {showAnswers && (
                <div className={`rbl-ui-feedback ${
                    isCorrect
                        ? "rbl-ui-feedback-correct"
                        : "rbl-ui-feedback-wrong"
                }`}>
                    <p>
                        {isCorrect
                            ? "Excellent! You understood what the story suggests."
                            : "Look carefully at the story clues and think about what they suggest."}
                    </p>

                    <div className="rbl-ui-correct-answer">
                        <strong>Correct answer:</strong>{" "}
                        {correctAnswers[0] ?? "Not available"}
                    </div>
                </div>
            )}
        </div>
    );
}
