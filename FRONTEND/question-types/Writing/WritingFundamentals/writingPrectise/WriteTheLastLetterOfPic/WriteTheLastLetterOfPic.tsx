
"use client";

import React, { useEffect, useState } from "react";
import "@/styles/worksheet.css";

import {
    WritingFundamentalsProps,
    parseWritingAnswer,
    getWritingCorrectAnswers
} from "@/app/components/Worksheet/Writing/WritingFundamentalsQuestionHelpers";

import { AnswerBox, answerMatches } from "@/renderer/questionHelpers";

interface LastLetterPicture {
    word: string;
    icon: string;
}

const WriteTheLastLetterOfPic: React.FC<WritingFundamentalsProps> = (props) => {

    const { data, userAnswer, showAnswers, onAnswerChange } = props;

    // Support both lowercase and uppercase API properties.
    const rawPictures =
        Array.isArray(data?.pictures) && data.pictures.length > 0
            ? data.pictures
            : Array.isArray(data?.words)
                ? data.words
                : [];

    const pictures: LastLetterPicture[] = rawPictures.map((item: any) => ({
        word: item.word ?? item.Word ?? "",
        icon: item.icon ?? item.Icon ?? ""
    }));

    const [answers, setAnswers] = useState<string[]>([]);

    useEffect(() => {
        setAnswers(parseWritingAnswer(userAnswer));
    }, [userAnswer, props.question?.questionNumber]);

    const correctAnswers = getWritingCorrectAnswers(props);

    const handleChange = (index: number, value: string) => {

        if (showAnswers) return;

        const updated = [...answers];

        updated[index] = value.slice(-1).toUpperCase();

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
        <div className="wllp-container">

            <div className="wllp-header">
                <h3>
                    {data.instruction || "Write the last letter."}
                </h3>

                {/* <p>
                    Look at each picture and write its ending letter.
                </p> */}
            </div>

            <div className="wllp-grid">

                {pictures.map((item, index) => {

                    const correct = isCorrect(index);

                    return (
                        <div className="wllp-card" key={`${item.word}-${index}`}>

                            <div className="wllp-picture">
                                {item.icon || "📝"}
                            </div>

                            <div className="wllp-answer-section">

                                <span className="wllp-hint">
                                    Last letter
                                </span>

                                <input
                                    type="text"
                                    maxLength={1}
                                    value={answers[index] ?? ""}
                                    onChange={(e) =>
                                        handleChange(index, e.target.value)
                                    }
                                    className={`wllp-input ${
                                        showAnswers
                                            ? correct
                                                ? "wllp-input-correct"
                                                : "wllp-input-wrong"
                                            : ""
                                    }`}
                                    placeholder="?"
                                    disabled={showAnswers}
                                    aria-label={`Last letter of ${item.word}`}
                                />

                            </div>

                            {showAnswers && (
                                <div className="wllp-correct">
                                    Correct answer: {
                                        correctAnswers[index] ??
                                        item.word.slice(-1).toUpperCase()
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

export default WriteTheLastLetterOfPic;
