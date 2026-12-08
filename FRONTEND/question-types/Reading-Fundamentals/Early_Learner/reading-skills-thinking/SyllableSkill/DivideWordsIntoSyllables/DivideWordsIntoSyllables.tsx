
"use client";

import React, { useMemo, useState } from "react";
import type { QuestionRendererProps } from "@/renderer/QuestionRendererTypes";
import "@/styles/worksheet.css";

type Payload = {
    Question?: string;
    Word?: string;
    Syllables?: string[];
    Hint?: string;
    Explanation?: string;
};

const DivideWordsIntoSyllables: React.FC<QuestionRendererProps> = ({
    question,
    showAnswers,
    onAnswerChange,
}) => {
    const payload = useMemo<Payload>(() => {
        try {
            return question.questionDataJson
                ? JSON.parse(question.questionDataJson)
                : {};
        } catch {
            return {};
        }
    }, [question.questionDataJson]);

    const [answer, setAnswer] = useState("");

    const correctAnswer = String(question.correctAnswer ?? "");

    const handleChange = (value: string) => {
        setAnswer(value);
        onAnswerChange(value);
    };

    const normalize = (value: string) =>
        value.toLowerCase().replace(/[\s-]+/g, "").trim();

    const isCorrect = normalize(answer) === normalize(correctAnswer);

    return (
        <div className="dws-question">
            {/* <div className="dws-heading">
                <span className="dws-icon">✂️</span>
                <div>
                    <h3>Divide into Syllables</h3>
                    <p>Break the word into smaller sound parts.</p>
                </div>
            </div> */}

            <div className="dws-card">
                <div className="dws-label">
                    Question {question.questionNumber}
                </div>

                <h4>{payload.Question || question.questionText}</h4>

                <div className="dws-word-area">
                    <span className="dws-caption">Break this word</span>
                    <div className="dws-word">{payload.Word}</div>
                    <div className="dws-cut-line">
                        <span>✂</span>
                    </div>
                    <p>Say each syllable separately.</p>
                </div>

                <label className="dws-answer-label" htmlFor={`dws-answer-${question.questionNumber}`}>
                    Write the syllables using hyphens
                </label>

                <input
                    id={`dws-answer-${question.questionNumber}`}
                    className="dws-input"
                    type="text"
                    value={answer}
                    onChange={(event) => handleChange(event.target.value)}
                    placeholder="Example: rab-bit"
                    disabled={showAnswers}
                    autoComplete="off"
                />

                <div className="dws-example">
                    ✏️ Example format: ba-na-na
                </div>

                {payload.Hint && !showAnswers && (
                    <div className="dws-hint">💡 {payload.Hint}</div>
                )}

                {showAnswers && (
                    <div className={`dws-feedback ${isCorrect ? "dws-good" : "dws-bad"}`}>
                        <strong>
                            {isCorrect
                                ? "Perfect syllable division! 🎉"
                                : `Correct division: ${correctAnswer}`}
                        </strong>

                        {payload.Syllables && (
                            <div className="dws-answer-parts">
                                {payload.Syllables.map((part, index) => (
                                    <span key={`${part}-${index}`}>{part}</span>
                                ))}
                            </div>
                        )}

                        <p>{payload.Explanation}</p>
                    </div>
                )}
            </div>
        </div>
    );
};

export default DivideWordsIntoSyllables;
