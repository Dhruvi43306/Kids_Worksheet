
"use client";

import React from "react";
import type { QuestionRendererProps } from "@/renderer/QuestionRendererTypes";
import "@/styles/worksheet.css";

type Payload = {
    QuestionKind?: string;
    Story?: string;
    Question?: string;
    Options?: string[];
    Problem?: string | null;
    Solution?: string | null;
};

const answerMatches = (
    value: string,
    correctAnswers: string[]
): boolean => {
    return correctAnswers.some(
        answer =>
            answer.trim().toLowerCase() === value.trim().toLowerCase()
    );
};

export default function StoryProblemAndSolution({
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
        <div className="sps-ui-container">
            {/* <div className="sps-ui-heading">
                <span className="sps-ui-icon">💡</span>

                <div>
                    <h3>Story Problem and Solution</h3>
                    <p>
                        Find the problem and discover how it was solved.
                    </p>
                </div>
            </div> */}

            <div className="sps-ui-story">
                <div className="sps-ui-story-label">
                    📖 Read the story
                </div>

                <p>
                    {payload?.Story || question.questionText}
                </p>
            </div>

            {payload?.Problem && (
                <div className="sps-ui-problem">
                    <span className="sps-ui-problem-icon">⚠️</span>

                    <div>
                        <strong>What is the problem?</strong>
                        <p>{payload.Problem}</p>
                    </div>
                </div>
            )}

            <div className="sps-ui-question">
                <span className="sps-ui-question-number">
                    Question {question.questionNumber}
                </span>

                <h4>
                    {payload?.Question || "How was the problem solved?"}
                </h4>
            </div>

            <div className="sps-ui-options">
                {options.map((option, index) => {
                    const selected = selectedAnswer === option;
                    const correct = answerMatches(option, correctAnswers);

                    return (
                        <button
                            type="button"
                            key={`${option}-${index}`}
                            className={[
                                "sps-ui-option",
                                selected ? "sps-ui-option-selected" : "",
                                showAnswers && correct
                                    ? "sps-ui-option-correct"
                                    : "",
                                showAnswers && selected && !correct
                                    ? "sps-ui-option-wrong"
                                    : ""
                            ]
                                .filter(Boolean)
                                .join(" ")}
                            onClick={() => onAnswerChange(option)}
                        >
                            <span className="sps-ui-option-letter">
                                {String.fromCharCode(65 + index)}
                            </span>

                            <span className="sps-ui-option-text">
                                {option}
                            </span>

                            {showAnswers && correct && (
                                <span className="sps-ui-result-icon">
                                    ✓
                                </span>
                            )}

                            {showAnswers && selected && !correct && (
                                <span className="sps-ui-result-icon">
                                    ✕
                                </span>
                            )}
                        </button>
                    );
                })}
            </div>

            {showAnswers && (
                <div
                    className={`sps-ui-feedback ${
                        isCorrect
                            ? "sps-ui-feedback-correct"
                            : "sps-ui-feedback-wrong"
                    }`}
                >
                    <p>
                        {isCorrect
                            ? "Well done! You found the solution."
                            : "Think about the problem and how the character solved it."}
                    </p>

                    <div className="sps-ui-correct-answer">
                        <strong>Correct answer:</strong>{" "}
                        {payload?.Solution || correctAnswers[0] || "Not available"}
                    </div>
                </div>
            )}
        </div>
    );
}
