
"use client";

import React, { useEffect, useState } from "react";
import "@/styles/worksheet.css";

import {
    WritingFundamentalsProps,
    parseWritingAnswer,
    getWritingCorrectAnswers
} from "@/app/components/Worksheet/Writing/WritingFundamentalsQuestionHelpers";

import { AnswerBox, answerMatches } from "@/renderer/questionHelpers";

const WriteUppercaseLowercasePairs: React.FC<WritingFundamentalsProps> = (props) => {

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
        <div className="wulp-container">

            <h3 className="wulp-instruction">
                {data.instruction ||
                    "Write the lowercase letter for each uppercase letter."}
            </h3>

            <div className="wulp-grid">

                {letters.map((letter, index) => {

                    const correct = isCorrect(index);

                    return (
                        <div className="wulp-card" key={`${letter}-${index}`}>

                            <span className="wulp-number">
                                {index + 1}
                            </span>

                            <div className="wulp-uppercase">
                                {letter}
                            </div>

                            <span className="wulp-arrow">
                                ↓
                            </span>

                            <input
                                className={`wulp-input ${
                                    showAnswers
                                        ? correct
                                            ? "wulp-input-correct"
                                            : "wulp-input-wrong"
                                        : ""
                                }`}
                                type="text"
                                maxLength={1}
                                value={answers[index] ?? ""}
                                disabled={showAnswers}
                                onChange={(e) =>
                                    handleChange(index, e.target.value)
                                }
                                placeholder="?"
                                aria-label={`Lowercase pair for ${letter}`}
                            />

                            {showAnswers && (
                                <span className="wulp-correct">
                                    Correct: {correctAnswers[index] ?? ""}
                                </span>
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

export default WriteUppercaseLowercasePairs;
