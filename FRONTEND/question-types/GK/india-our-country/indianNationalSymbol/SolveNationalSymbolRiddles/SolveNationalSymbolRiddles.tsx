
"use client";

import React from "react";
import type { QuestionRendererProps } from "@/renderer/QuestionRendererTypes";
import "@/styles/worksheet.css";

interface NationalSymbolRiddleQuestion {
  riddle?: string;
  hint?: string;
}

export default function SolveNationalSymbolRiddles({
  data,
  showAnswers,
  userAnswer,
  onAnswerChange,
  correctAnswers,
}: QuestionRendererProps) {
  const questionData = data as typeof data & {
    instruction?: unknown;
    questions?: unknown;
    riddle?: unknown;
    hint?: unknown;
  };

  const questions: NationalSymbolRiddleQuestion[] =
    Array.isArray(questionData.questions)
      ? (questionData.questions as NationalSymbolRiddleQuestion[])
      : [
          {
            riddle: String(questionData.riddle || ""),
            hint: String(questionData.hint || ""),
          },
        ];

  const answers: string[] = Array.isArray(userAnswer)
    ? userAnswer
    : [];

  const handleAnswerChange = (index: number, value: string) => {
    const updatedAnswers = [...answers];
    updatedAnswers[index] = value;
    onAnswerChange(updatedAnswers);
  };

  return (
    <div className="national-symbol-riddle-container">
      <p className="national-symbol-riddle-instruction">
        {String(
          questionData.instruction ||
            "Read each riddle and write the correct national symbol."
        )}
      </p>

      <div className="national-symbol-riddle-list">
        {questions.map((item, index) => {
          const correctAnswer =
            correctAnswers[index] || correctAnswers[0] || "";

          const userValue = answers[index] || "";

          const isCorrect =
            userValue.trim().toLowerCase() ===
            correctAnswer.trim().toLowerCase();

          return (
            <div
              className="national-symbol-riddle-card"
              key={index}
            >
              <h3 className="national-symbol-riddle-number">
                Question {index + 1}
              </h3>

              <div className="national-symbol-riddle-box">
                <span className="national-symbol-riddle-icon">
                  ?
                </span>

                <p>{item.riddle}</p>
              </div>

              <p className="national-symbol-riddle-hint">
                <strong>Hint:</strong> {item.hint}
              </p>

              <label className="national-symbol-riddle-label">
                Your Answer:
              </label>

              <input
                type="text"
                className="national-symbol-riddle-input"
                placeholder="Enter national symbol name"
                value={userValue}
                disabled={showAnswers}
                onChange={(e) =>
                  handleAnswerChange(index, e.target.value)
                }
              />

              {showAnswers && (
                <div
                  className={`national-symbol-riddle-feedback ${
                    isCorrect ? "correct" : "incorrect"
                  }`}
                >
                  <span>
                    {isCorrect ? "Correct!" : "Correct Answer:"}
                  </span>

                  {!isCorrect && (
                    <strong>{correctAnswer}</strong>
                  )}
                </div>
              )}
            </div>
          );
        })}
      </div>
    </div>
  );
}
