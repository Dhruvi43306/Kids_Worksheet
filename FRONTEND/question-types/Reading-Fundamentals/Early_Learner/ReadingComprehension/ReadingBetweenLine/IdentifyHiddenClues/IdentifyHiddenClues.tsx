
"use client";

import React from "react";
import type { QuestionRendererProps } from "@/renderer/QuestionRendererTypes";
import "@/styles/worksheet.css";

type Payload = {
    QuestionKind?: string;
    Story?: string;
    Question?: string;
    Options?: string[];
    ClueExplanation?: string | null;
};

const answerMatches = (
    value: string,
    correctAnswers: string[]
): boolean =>
    correctAnswers.some(
        answer =>
            answer.trim().toLowerCase() === value.trim().toLowerCase()
    );

export default function IdentifyHiddenClues({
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
        <div className="ihc-ui-container">
            {/* <div className="ihc-ui-heading">
                <span className="ihc-ui-icon">🔍</span>
                <div>
                    <h3>Identify Hidden Clues</h3>
                    <p>Become a story detective and find the important detail.</p>
                </div>
            </div> */}

            {/* <div className="ihc-ui-story">
                <div className="ihc-ui-story-label">
                    📖 Read the story carefully
                </div>
                <p>{payload?.Story || question.questionText}</p>
            </div> */}

            {/* <div className="ihc-ui-detective">
                <span>🕵️</span>
                <div>
                    <strong>Detective challenge!</strong>
                    <p>Which detail gives you a clue about the answer?</p>
                </div>
            </div> */}

            <div className="ihc-ui-question">
                <span className="ihc-ui-question-number">
                    Question {question.questionNumber}
                </span>
                <h4>{payload?.Question || question.questionText}</h4>
            </div>

            <div className="ihc-ui-options">
                {options.map((option, index) => {
                    const selected = selectedAnswer === option;
                    const correct = answerMatches(option, correctAnswers);

                    return (
                        <button
                            type="button"
                            key={`${option}-${index}`}
                            className={[
                                "ihc-ui-option",
                                selected ? "ihc-ui-option-selected" : "",
                                showAnswers && correct ? "ihc-ui-option-correct" : "",
                                showAnswers && selected && !correct ? "ihc-ui-option-wrong" : ""
                            ].filter(Boolean).join(" ")}
                            onClick={() => onAnswerChange(option)}
                        >
                            <span className="ihc-ui-option-letter">
                                {String.fromCharCode(65 + index)}
                            </span>

                            <span className="ihc-ui-option-text">{option}</span>

                            {showAnswers && correct && (
                                <span className="ihc-ui-result-icon">✓</span>
                            )}

                            {showAnswers && selected && !correct && (
                                <span className="ihc-ui-result-icon">✕</span>
                            )}
                        </button>
                    );
                })}
            </div>

            {showAnswers && (
                <div className={`ihc-ui-feedback ${
                    isCorrect
                        ? "ihc-ui-feedback-correct"
                        : "ihc-ui-feedback-wrong"
                }`}>
                    <p>
                        {isCorrect
                            ? "Fantastic detective work! You found the important clue."
                            : "Read the story again and look for the detail that supports the answer."}
                    </p>

                    <div className="ihc-ui-correct-answer">
                        <strong>Correct answer:</strong>{" "}
                        {correctAnswers[0] ?? "Not available"}
                    </div>

                    {payload?.ClueExplanation && (
                        <div className="ihc-ui-explanation">
                            <strong>Why is this the clue?</strong>
                            <p>{payload.ClueExplanation}</p>
                        </div>
                    )}
                </div>
            )}
        </div>
    );
}
