
"use client";

import React from "react";
import type { QuestionRendererProps } from "@/renderer/QuestionRendererTypes";
import "@/styles/worksheet.css";

type Payload = {
    QuestionKind?: string;
    Story?: string;
    Question?: string;
    Events?: string[];
    Options?: string[];
    MissingEventIndex?: number;
    Explanation?: string;
};

const answerMatches = (value: string, correctAnswers: string[]): boolean =>
    correctAnswers.some(
        answer => answer.trim().toLowerCase() === value.trim().toLowerCase()
    );

export default function IdentifyMissingEvents({
    question,
    data,
    showAnswers,
    userAnswer,
    onAnswerChange,
    correctAnswers
}: QuestionRendererProps) {
    const payload = (data ?? {}) as Payload;
    const events = payload.Events ?? [];
    const options = payload.Options ?? [];
    const selectedAnswer = userAnswer ?? "";
    const correctAnswer = correctAnswers?.[0] ?? "";
    const missingIndex = payload.MissingEventIndex ?? -1;

    return (
        <div className="ime-ui-container">
            {/* <div className="ime-ui-header">
                <span className="ime-ui-number">
                    Question {question.questionNumber}
                </span>
                <h3>🧩 Identify Missing Events</h3>
            </div> */}

            {payload.Story && (
                <div className="ime-ui-story">
                    <h4>📖 Read the story</h4>
                    <p>{payload.Story}</p>
                </div>
            )}

            <div className="ime-ui-question">
                {payload.Question || question.questionText}
            </div>

            {/* <p className="ime-ui-instruction">
                Look at the events and find what is missing.
            </p> */}

            <div className="ime-ui-events">
                {events.map((event, index) => {
                    const isMissingPosition = index === missingIndex;
                    const displayedEvent =
                        isMissingPosition && showAnswers
                            ? correctAnswer
                            : event;

                    return (
                        <div
                            key={`${event}-${index}`}
                            className={[
                                "ime-ui-event",
                                isMissingPosition ? "ime-ui-missing" : "",
                                isMissingPosition && showAnswers
                                    ? "ime-ui-filled"
                                    : ""
                            ].filter(Boolean).join(" ")}
                        >
                            <span className="ime-ui-event-number">
                                {index + 1}
                            </span>

                            <span className="ime-ui-event-text">
                                {displayedEvent}
                            </span>

                            {isMissingPosition && !showAnswers && (
                                <span className="ime-ui-blank-label">
                                    Missing event
                                </span>
                            )}

                            {isMissingPosition && showAnswers && (
                                <span className="ime-ui-status">✓</span>
                            )}
                        </div>
                    );
                })}
            </div>

            <div className="ime-ui-options-heading">
                Choose the missing event:
            </div>

            <div className="ime-ui-options">
                {options.map((option, index) => {
                    const isSelected = selectedAnswer === option;
                    const isCorrect =
                        showAnswers &&
                        answerMatches(option, correctAnswers ?? []);
                    const isWrong =
                        showAnswers && isSelected && !isCorrect;

                    return (
                        <button
                            type="button"
                            key={`${option}-${index}`}
                            className={[
                                "ime-ui-option",
                                isSelected ? "ime-ui-selected" : "",
                                isCorrect ? "ime-ui-correct" : "",
                                isWrong ? "ime-ui-wrong" : ""
                            ].filter(Boolean).join(" ")}
                            onClick={() => onAnswerChange(option)}
                            disabled={showAnswers}
                        >
                            <span className="ime-ui-option-letter">
                                {String.fromCharCode(65 + index)}
                            </span>

                            <span>{option}</span>

                            {isCorrect && (
                                <span className="ime-ui-status">✓</span>
                            )}

                            {isWrong && (
                                <span className="ime-ui-status">✗</span>
                            )}
                        </button>
                    );
                })}
            </div>

            {showAnswers && (
                <div className="ime-ui-feedback">
                    <div className="ime-ui-correct-answer">
                        <strong>Missing event:</strong>{" "}
                        {correctAnswer || "Not available"}
                    </div>

                    {payload.Explanation && (
                        <p className="ime-ui-explanation">
                            💡 {payload.Explanation}
                        </p>
                    )}
                </div>
            )}
        </div>
    );
}
