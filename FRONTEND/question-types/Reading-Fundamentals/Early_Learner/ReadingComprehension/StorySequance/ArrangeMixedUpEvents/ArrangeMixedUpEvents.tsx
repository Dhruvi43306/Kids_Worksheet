
"use client";

import React, { useEffect, useState } from "react";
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

export default function ArrangeMixedUpEvents({
    question,
    data,
    showAnswers,
    userAnswer,
    onAnswerChange,
    correctAnswers
}: QuestionRendererProps) {
    const payload = (data ?? {}) as Payload;
    const events = payload.Events ?? [];
    const correctOrder = (correctAnswers?.[0] ?? "")
        .split("|||")
        .filter(Boolean);

    const [orderedEvents, setOrderedEvents] = useState<string[]>(events);

    useEffect(() => {
        const savedOrder = (userAnswer ?? "")
            .split("|||")
            .filter(Boolean);

        if (savedOrder.length === events.length) {
            setOrderedEvents(savedOrder);
        } else {
            setOrderedEvents(events);
        }
    }, [question.questionNumber, events, userAnswer]);

    const moveEvent = (index: number, direction: number) => {
        if (showAnswers) return;

        const nextIndex = index + direction;

        if (nextIndex < 0 || nextIndex >= orderedEvents.length) return;

        const updated = [...orderedEvents];
        [updated[index], updated[nextIndex]] = [
            updated[nextIndex],
            updated[index]
        ];

        setOrderedEvents(updated);
        onAnswerChange(updated.join("|||"));
    };

    const isCorrectOrder =
        showAnswers &&
        orderedEvents.length === correctOrder.length &&
        orderedEvents.every((event, index) => event === correctOrder[index]);

    return (
        <div className="ame-ui-container">
            {/* <div className="ame-ui-header">
                <span className="ame-ui-number">
                    Question {question.questionNumber}
                </span>
                <h3>🔀 Arrange Mixed-Up Events</h3>
            </div> */}

            {payload.Story && (
                <div className="ame-ui-story">
                    <h4>📖 Read the story</h4>
                    <p>{payload.Story}</p>
                </div>
            )}

            <div className="ame-ui-question">
                {payload.Question || question.questionText}
            </div>

            {/* <p className="ame-ui-instruction">
                Move the events up or down to put them in the correct order.
            </p> */}

            <div className="ame-ui-events">
                {orderedEvents.map((event, index) => {
                    const correctIndex = correctOrder.indexOf(event);
                    const isInCorrectPosition =
                        showAnswers && correctIndex === index;

                    return (
                        <div
                            key={`${event}-${index}`}
                            className={[
                                "ame-ui-event",
                                isInCorrectPosition ? "ame-ui-correct" : "",
                                showAnswers && !isInCorrectPosition
                                    ? "ame-ui-wrong"
                                    : ""
                            ].filter(Boolean).join(" ")}
                        >
                            <span className="ame-ui-event-number">
                                {index + 1}
                            </span>

                            <span className="ame-ui-event-text">{event}</span>

                            {!showAnswers && (
                                <div className="ame-ui-controls">
                                    <button
                                        type="button"
                                        onClick={() => moveEvent(index, -1)}
                                        disabled={index === 0}
                                        aria-label="Move event up"
                                    >
                                        ↑
                                    </button>

                                    <button
                                        type="button"
                                        onClick={() => moveEvent(index, 1)}
                                        disabled={index === orderedEvents.length - 1}
                                        aria-label="Move event down"
                                    >
                                        ↓
                                    </button>
                                </div>
                            )}

                            {showAnswers && (
                                <span className="ame-ui-status">
                                    {isInCorrectPosition ? "✓" : "✗"}
                                </span>
                            )}
                        </div>
                    );
                })}
            </div>

            {showAnswers && (
                <div className="ame-ui-feedback">
                    <div className="ame-ui-result">
                        <strong>
                            {isCorrectOrder ? "Excellent! Correct order." : "Correct order:"}
                        </strong>

                        {!isCorrectOrder && (
                            <ol>
                                {correctOrder.map((event, index) => (
                                    <li key={`${event}-${index}`}>{event}</li>
                                ))}
                            </ol>
                        )}
                    </div>

                    {payload.Explanation && (
                        <p className="ame-ui-explanation">
                            💡 {payload.Explanation}
                        </p>
                    )}
                </div>
            )}
        </div>
    );
}
