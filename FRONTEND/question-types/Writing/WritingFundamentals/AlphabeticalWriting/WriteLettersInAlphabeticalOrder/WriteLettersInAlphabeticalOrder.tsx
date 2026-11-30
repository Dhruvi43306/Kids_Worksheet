
"use client";

import React, { useEffect, useState } from "react";
import "@/styles/worksheet.css";

import {
    WritingFundamentalsProps,
    parseWritingAnswer,
    getWritingCorrectAnswers
} from "@/app/components/Worksheet/Writing/WritingFundamentalsQuestionHelpers";

import { AnswerBox, answerMatches } from "@/renderer/questionHelpers";

const WriteLettersInAlphabeticalOrder: React.FC<WritingFundamentalsProps> = (props) => {

    const { data, userAnswer, showAnswers, onAnswerChange } = props;

    const letters = data.letters ?? [];

    const [answers, setAnswers] = useState<string[]>([]);

    useEffect(() => {
        setAnswers(parseWritingAnswer(userAnswer));
    }, [userAnswer, props.question?.questionNumber]);

    const correctAnswers = getWritingCorrectAnswers(props);

    const handleChange = (index: number, value: string) => {

        if (showAnswers) return;

        const updated = [...answers];

        updated[index] = value.slice(-1).toLowerCase();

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
        <div className="wao-container">

            <h3 className="wao-instruction">
                {data.instruction || "Write the letters in alphabetical order."}
            </h3>

            <div className="wao-given-section">

                <div className="wao-letter-list">
                    {letters.map((letter, index) => (
                        <span className="wao-given-letter" key={index}>
                            {letter}
                        </span>
                    ))}
                </div>

            </div>

            <div className="wao-answer-section">

                <div className="wao-answer-list">

                    {letters.map((_, index) => {

                        const correct = isCorrect(index);

                        return (
                            <div className="wao-answer-item" key={index}>

                                <span className="wao-answer-number">
                                    {index + 1}
                                </span>

                                <input
                                    className={`wao-answer-input ${
                                        showAnswers
                                            ? correct
                                                ? "wao-input-correct"
                                                : "wao-input-wrong"
                                            : ""
                                    }`}
                                    type="text"
                                    maxLength={1}
                                    value={answers[index] ?? ""}
                                    disabled={showAnswers}
                                    onChange={(e) =>
                                        handleChange(index, e.target.value)
                                    }
                                    aria-label={`Alphabetical position ${index + 1}`}
                                />

                                {showAnswers && (
                                    <span className="wao-correct-answer">
                                        Correct: {correctAnswers[index] ?? ""}
                                    </span>
                                )}

                            </div>
                        );
                    })}

                </div>

            </div>

            {showAnswers && (
                <AnswerBox
                    answer={correctAnswers.join(", ")}
                />
            )}

        </div>
    );
};

export default WriteLettersInAlphabeticalOrder;
