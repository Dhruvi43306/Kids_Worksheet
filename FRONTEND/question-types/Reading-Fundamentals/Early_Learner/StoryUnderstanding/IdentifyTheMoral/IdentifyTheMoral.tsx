
"use client";

import React from "react";
import type { QuestionRendererProps } from "@/renderer/QuestionRendererTypes";
import "@/styles/worksheet.css";

type Payload = {
    QuestionKind?: string;
    Story?: string;
    Question?: string;
    Options?: string[];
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

export default function IdentifyTheMoral({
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
        <div className="itm-ui-container">
            {/* <div className="itm-ui-heading">
                <span className="itm-ui-icon">🌟</span>

                <div>
                    <h3>Identify the Moral</h3>
                    <p>
                        Read the story and discover the lesson it teaches.
                    </p>
                </div>
            </div> */}

            <div className="itm-ui-story">
                <div className="itm-ui-story-label">
                    📚 A little story
                </div>

                <p>
                    {payload?.Story || question.questionText}
                </p>
            </div>

            {/* <div className="itm-ui-thinking">
                <span className="itm-ui-thinking-icon">🤔</span>
                <span>
                    What can we learn from this story?
                </span>
            </div> */}

            <div className="itm-ui-question">
                <span className="itm-ui-question-number">
                    Question {question.questionNumber}
                </span>

                <h4>
                    {payload?.Question || "What is the moral of this story?"}
                </h4>
            </div>

            <div className="itm-ui-options">
                {options.map((option, index) => {
                    const selected = selectedAnswer === option;
                    const correct = answerMatches(option, correctAnswers);

                    return (
                        <button
                            type="button"
                            key={`${option}-${index}`}
                            className={[
                                "itm-ui-option",
                                selected ? "itm-ui-option-selected" : "",
                                showAnswers && correct
                                    ? "itm-ui-option-correct"
                                    : "",
                                showAnswers && selected && !correct
                                    ? "itm-ui-option-wrong"
                                    : ""
                            ]
                                .filter(Boolean)
                                .join(" ")}
                            onClick={() => onAnswerChange(option)}
                        >
                            <span className="itm-ui-option-letter">
                                {String.fromCharCode(65 + index)}
                            </span>

                            <span className="itm-ui-option-text">
                                {option}
                            </span>

                            {showAnswers && correct && (
                                <span className="itm-ui-result-icon">
                                    ✓
                                </span>
                            )}

                            {showAnswers && selected && !correct && (
                                <span className="itm-ui-result-icon">
                                    ✕
                                </span>
                            )}
                        </button>
                    );
                })}
            </div>

            {showAnswers && (
                <div
                    className={`itm-ui-feedback ${
                        isCorrect
                            ? "itm-ui-feedback-correct"
                            : "itm-ui-feedback-wrong"
                    }`}
                >
                    <p>
                        {isCorrect
                            ? "Excellent! You understood the lesson of the story."
                            : "Think about what the characters did and what the story teaches us."}
                    </p>

                    <div className="itm-ui-correct-answer">
                        <strong>Correct answer:</strong>{" "}
                        {correctAnswers[0] ?? "Not available"}
                    </div>
                </div>
            )}
        </div>
    );
}
