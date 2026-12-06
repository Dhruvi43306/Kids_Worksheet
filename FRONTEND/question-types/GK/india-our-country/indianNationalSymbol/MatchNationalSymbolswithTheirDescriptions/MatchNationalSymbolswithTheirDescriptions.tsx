
"use client";

import React from "react";
import type { QuestionRendererProps } from "@/renderer/QuestionRendererTypes";
import "@/styles/worksheet.css";

interface NationalSymbolDescriptionQuestion {
  symbol?: string;
  options?: string[];
}

export default function MatchNationalSymbolswithTheirDescriptions({
  data,
  showAnswers,
  userAnswer,
  onAnswerChange,
  correctAnswers,
}: QuestionRendererProps) {
  const questionData = data as typeof data & {
    instruction?: unknown;
    questions?: unknown;
    symbol?: unknown;
    options?: unknown;
  };

  const questions: NationalSymbolDescriptionQuestion[] =
    Array.isArray(questionData.questions)
      ? (questionData.questions as NationalSymbolDescriptionQuestion[])
      : [
          {
            symbol: String(questionData.symbol || ""),
            options: Array.isArray(questionData.options)
              ? (questionData.options as string[])
              : [],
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
    <div className="national-symbol-description-container">
      <p className="national-symbol-description-instruction">
        {String(
          questionData.instruction ||
            "Match each national symbol with its correct description."
        )}
      </p>

      <div className="national-symbol-description-list">
        {questions.map((item, index) => {
          const correctAnswer =
            correctAnswers[index] || correctAnswers[0] || "";

          const userValue = answers[index] || "";

          const isCorrect =
            userValue.trim().toLowerCase() ===
            correctAnswer.trim().toLowerCase();

          return (
            <div
              className="national-symbol-description-card"
              key={index}
            >
              <h3 className="national-symbol-description-number">
                Question {index + 1}
              </h3>

              <div className="national-symbol-description-symbol">
                {item.symbol}
              </div>

              <p className="national-symbol-description-label">
                Choose the correct description:
              </p>

              <div className="national-symbol-description-options">
                {(item.options || []).map((option, optionIndex) => {
                  const selected = userValue === option;
                  const correct = option === correctAnswer;

                  let optionClass = "";

                  if (showAnswers && correct) {
                    optionClass = "correct";
                  } else if (showAnswers && selected && !correct) {
                    optionClass = "incorrect";
                  } else if (selected) {
                    optionClass = "selected";
                  }

                  return (
                    <button
                      type="button"
                      key={optionIndex}
                      className={`national-symbol-description-option ${optionClass}`}
                      disabled={showAnswers}
                      onClick={() =>
                        handleAnswerChange(index, option)
                      }
                    >
                      <span className="national-symbol-description-option-letter">
                        {String.fromCharCode(65 + optionIndex)}.
                      </span>

                      {option}
                    </button>
                  );
                })}
              </div>

              {showAnswers && (
                <div
                  className={`national-symbol-description-feedback ${
                    isCorrect ? "correct" : "incorrect"
                  }`}
                >
                  {isCorrect
                    ? "Correct!"
                    : `Correct Answer: ${correctAnswer}`}
                </div>
              )}
            </div>
          );
        })}
      </div>
    </div>
  );
}
