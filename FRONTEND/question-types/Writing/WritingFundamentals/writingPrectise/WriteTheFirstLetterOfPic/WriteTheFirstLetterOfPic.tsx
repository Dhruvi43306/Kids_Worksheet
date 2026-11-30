
"use client";

import React, { useEffect, useState } from "react";
import "@/styles/worksheet.css";

import {
    WritingFundamentalsProps,
    parseWritingAnswer,
    getWritingCorrectAnswers
} from "@/app/components/Worksheet/Writing/WritingFundamentalsQuestionHelpers";

import { AnswerBox, answerMatches } from "@/renderer/questionHelpers";

interface FirstLetterPicture {
    word: string;
    icon: string;
}

const WriteTheFirstLetterOfPic: React.FC<WritingFundamentalsProps> = (props) => {

    const { data, userAnswer, showAnswers, onAnswerChange } = props;

    // Support both lowercase and uppercase API properties.
    const rawPictures =
        Array.isArray(data?.pictures) && data.pictures.length > 0
            ? data.pictures
            : Array.isArray(data?.words)
                ? data.words
                : [];

    const pictures: FirstLetterPicture[] = rawPictures.map((item: any) => ({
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
        <div className="wflp-container">

            <div className="wflp-header">
                <h3>
                    {data.instruction || "Write the first letter."}
                </h3>
            </div>

            <div className="wflp-grid">

                {pictures.map((item, index) => {

                    const correct = isCorrect(index);

                    return (
                        <div className="wflp-card" key={`${item.word}-${index}`}>

                            <div className="wflp-picture">
                                {item.icon || "📝"}
                            </div>

                            <div className="wflp-answer-section">

                                <span className="wflp-hint">
                                    First letter
                                </span>

                                <input
                                    type="text"
                                    maxLength={1}
                                    value={answers[index] ?? ""}
                                    onChange={(e) =>
                                        handleChange(index, e.target.value)
                                    }
                                    className={`wflp-input ${
                                        showAnswers
                                            ? correct
                                                ? "wflp-input-correct"
                                                : "wflp-input-wrong"
                                            : ""
                                    }`}
                                    placeholder="?"
                                    disabled={showAnswers}
                                    aria-label={`First letter of ${item.word}`}
                                />

                            </div>

                            {showAnswers && (
                                <div className="wflp-correct">
                                    Correct answer: {
                                        correctAnswers[index] ??
                                        item.word.charAt(0).toUpperCase()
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

export default WriteTheFirstLetterOfPic;
