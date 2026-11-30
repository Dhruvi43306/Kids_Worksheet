
"use client";

import React, { useEffect, useState } from "react";
import "@/styles/worksheet.css";

import {
    WritingFundamentalsProps,
    parseWritingAnswer,
    getWritingCorrectAnswers
} from "@/app/components/Worksheet/Writing/WritingFundamentalsQuestionHelpers";

import { AnswerBox, answerMatches } from "@/renderer/questionHelpers";

const CompleteTheMissingLetters: React.FC<WritingFundamentalsProps> = (props) => {

    const { data, userAnswer, showAnswers, onAnswerChange } = props;

    const sequence = data.sequence ?? [];
    const missingPositions = data.missingPositions ?? [];

    const [answers, setAnswers] = useState<string[]>([]);

    useEffect(() => {
        setAnswers(parseWritingAnswer(userAnswer));
    }, [userAnswer, props.question?.questionNumber]);

    const correctAnswers = getWritingCorrectAnswers(props);

    const handleChange = (position: number, value: string) => {

        if (showAnswers) return;

        const answerIndex = missingPositions.indexOf(position);

        if (answerIndex < 0) return;

        const updated = [...answers];

        updated[answerIndex] = value.slice(-1).toLowerCase();

        setAnswers(updated);

        onAnswerChange(updated.join(","));
    };

    const isCorrect = (answerIndex: number) => {
        return answerMatches(
            answers[answerIndex] ?? "",
            correctAnswers.slice(answerIndex, answerIndex + 1)
        );
    };

    return (
        <div className="cml-container">

            <h3 className="cml-instruction">
                {data.instruction || "Complete the missing letters."}
            </h3>

            <div className="cml-sequence">

                {sequence.map((letter, index) => {

                    const answerIndex = missingPositions.indexOf(index);

                    const isMissing = answerIndex !== -1;

                    const userValue = answers[answerIndex] ?? "";

                    const correct = isMissing && isCorrect(answerIndex);

                    return (
                        <div className="cml-item" key={index}>

                            {isMissing ? (

                                <input
                                    className={`cml-input ${
                                        showAnswers
                                            ? correct
                                                ? "cml-input-correct"
                                                : "cml-input-wrong"
                                            : ""
                                    }`}
                                    type="text"
                                    maxLength={1}
                                    value={userValue}
                                    disabled={showAnswers}
                                    onChange={(e) =>
                                        handleChange(index, e.target.value)
                                    }
                                    aria-label={`Missing letter ${answerIndex + 1}`}
                                />

                            ) : (

                                <span className="cml-letter">
                                    {letter}
                                </span>

                            )}

                            {showAnswers && isMissing && (
                                <span className="cml-correct">
                                    Correct: {correctAnswers[answerIndex] ?? ""}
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

export default CompleteTheMissingLetters;
