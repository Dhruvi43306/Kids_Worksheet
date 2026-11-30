
"use client";

import React, { useEffect, useState } from "react";
import "@/styles/worksheet.css";

import {
    WritingFundamentalsProps,
    parseWritingAnswer,
    getWritingCorrectAnswers
} from "@/app/components/Worksheet/Writing/WritingFundamentalsQuestionHelpers";

import { AnswerBox, answerMatches } from "@/renderer/questionHelpers";

interface WritingWord {
    visualType: string;
    word?: string;
    icon: string;
    answerLength?: number;
}

const TraceTheGivenWords: React.FC<WritingFundamentalsProps> = (props) => {

    const { data, userAnswer, showAnswers, onAnswerChange } = props;

   const words: WritingWord[] = Array.isArray(data?.words)
    ? data.words.map((item: any) => ({
        visualType: item.visualType ?? item.VisualType ?? "database",
        word: item.word ?? item.Word ?? "",
        icon: item.icon ?? item.Icon ?? "",
        answerLength: item.answerLength ?? item.AnswerLength ?? 1
    }))
    : [];

    const [answers, setAnswers] = useState<string[]>([]);

    useEffect(() => {
        setAnswers(parseWritingAnswer(userAnswer));
    }, [userAnswer, props.question?.questionNumber]);

    const correctAnswers = getWritingCorrectAnswers(props);

    const handleChange = (index: number, value: string) => {

        if (showAnswers) return;

        const updated = [...answers];

        updated[index] = value;

        setAnswers(updated);

        onAnswerChange(updated.join(","));
    };

    const isCorrect = (index: number) => {
        return answerMatches(
            answers[index] ?? "",
            correctAnswers.slice(index, index + 1)
        );
    };

    return (
        <div className="twg-container">

            <div className="twg-header">
                <h3>
                    {data.instruction || "Trace the given words."}
                </h3>

                {/* <p>Follow the letters and practice writing.</p> */}
            </div>

            <div className="twg-word-grid">

                {words.map((item, index) => {

                    const word = typeof item.word === "string"
                        ? item.word
                        : "";

                    const correct = isCorrect(index);

                    return (
                        <div
                            className="twg-word-card"
                            key={`${word}-${index}`}
                        >

                           {item.icon && (
    <div className="twg-picture">
        <span>{item.icon}</span>
    </div>
)}

                            <div className="twg-word-guide">

                                <span className="twg-guide-label">
                                    Trace here
                                </span>

                                <div className="twg-trace-word">
                                    {word.split("").map((letter, letterIndex) => (
                                        <span key={letterIndex}>
                                            {letter}
                                        </span>
                                    ))}
                                </div>

                            </div>

                            <input
                                className={`twg-answer-input ${
                                    showAnswers
                                        ? correct
                                            ? "twg-input-correct"
                                            : "twg-input-wrong"
                                        : ""
                                }`}
                                type="text"
                                value={answers[index] ?? ""}
                                onChange={(e) =>
                                    handleChange(index, e.target.value)
                                }
                                placeholder="Write here"
                                disabled={showAnswers}
                            />

                            {showAnswers && (
                                <div className="twg-correct-answer">
                                    Correct answer: {
                                        correctAnswers[index] ?? word
                                    }
                                </div>
                            )}

                        </div>
                    );
                })}

            </div>

            {showAnswers && (
                <AnswerBox
                    answer={correctAnswers.join(", ")}
                />
            )}

        </div>
    );
};

export default TraceTheGivenWords;
