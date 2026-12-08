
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

export default function CompleteTheStoryTimeline({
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
        <div className="cst-ui-container">
            {/* <div className="cst-ui-header">
                <span className="cst-ui-number">
                    Question {question.questionNumber}
                </span>
                <h3>🕒 Complete the Story Timeline</h3>
            </div> */}

            {payload.Story && (
                <div className="cst-ui-story">
                    <h4>📖 Read the story</h4>
                    <p>{payload.Story}</p>
                </div>
            )}

            <div className="cst-ui-question">
                {payload.Question || question.questionText}
            </div>
{/* 
            <p className="cst-ui-instruction">
                Look at the timeline. Choose the event that completes the story.
            </p> */}

            <div className="cst-ui-timeline">
                {events.map((event, index) => {
                    const isMissingPosition = index === missingIndex;
                    const displayedEvent =
                        isMissingPosition && showAnswers
                            ? correctAnswer
                            : event;

                    return (
                        <div className="cst-ui-timeline-item" key={`${event}-${index}`}>
                            <div className="cst-ui-timeline-marker">
                                <span>{index + 1}</span>
                                {index !== events.length - 1 && (
                                    <div className="cst-ui-timeline-line" />
                                )}
                            </div>

                            <div
                                className={[
                                    "cst-ui-event",
                                    isMissingPosition ? "cst-ui-missing" : "",
                                    isMissingPosition && showAnswers
                                        ? "cst-ui-filled"
                                        : ""
                                ].filter(Boolean).join(" ")}
                            >
                                <span className="cst-ui-event-text">
                                    {displayedEvent}
                                </span>

                                {isMissingPosition && !showAnswers && (
                                    <span className="cst-ui-blank-label">
                                        Missing event
                                    </span>
                                )}

                                {isMissingPosition && showAnswers && (
                                    <span className="cst-ui-status">✓</span>
                                )}
                            </div>
                        </div>
                    );
                })}
            </div>

            <div className="cst-ui-options-heading">
                Choose the event for the missing position:
            </div>

            <div className="cst-ui-options">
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
                                "cst-ui-option",
                                isSelected ? "cst-ui-selected" : "",
                                isCorrect ? "cst-ui-correct" : "",
                                isWrong ? "cst-ui-wrong" : ""
                            ].filter(Boolean).join(" ")}
                            onClick={() => onAnswerChange(option)}
                            disabled={showAnswers}
                        >
                            <span className="cst-ui-option-letter">
                                {String.fromCharCode(65 + index)}
                            </span>

                            <span>{option}</span>

                            {isCorrect && (
                                <span className="cst-ui-status">✓</span>
                            )}

                            {isWrong && (
                                <span className="cst-ui-status">✗</span>
                            )}
                        </button>
                    );
                })}
            </div>

            {showAnswers && (
                <div className="cst-ui-feedback">
                    <div className="cst-ui-correct-answer">
                        <strong>Missing timeline event:</strong>{" "}
                        {correctAnswer || "Not available"}
                    </div>

                    {payload.Explanation && (
                        <p className="cst-ui-explanation">
                            💡 {payload.Explanation}
                        </p>
                    )}
                </div>
            )}
        </div>
    );
}
