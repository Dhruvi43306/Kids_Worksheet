
"use client";

import React from "react";
import type { QuestionRendererProps } from "@/renderer/QuestionRendererTypes";
import "@/styles/worksheet.css";

interface IndianStateCapitalQuestion {
  state?: string;
  options?: string[];
}

export default function MatchIndianStatesTheirCapitals({
  data,
  showAnswers,
  userAnswer,
  onAnswerChange,
  correctAnswers,
}: QuestionRendererProps) {
  const questionData = data as typeof data & {
    instruction?: unknown;
    questions?: unknown;
    state?: unknown;
    options?: unknown;
  };

  const questions: IndianStateCapitalQuestion[] =
    Array.isArray(questionData.questions)
      ? (questionData.questions as IndianStateCapitalQuestion[])
      : [
          {
            state: String(questionData.state || ""),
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
    <div className="indian-state-capital-container">
      <p className="indian-state-capital-instruction">
        {String(
          questionData.instruction ||
            "Choose the correct capital city for each Indian state."
        )}
      </p>

      <div className="indian-state-capital-list">
        {questions.map((item, index) => {
          const correctAnswer =
            correctAnswers[index] || correctAnswers[0] || "";

          const userValue = answers[index] || "";

          const isCorrect =
            userValue.trim().toLowerCase() ===
            correctAnswer.trim().toLowerCase();

          return (
            <div
              className="indian-state-capital-card"
              key={index}
            >
              <h3 className="indian-state-capital-number">
                Question {index + 1}
              </h3>

              <div className="indian-state-capital-state">
                {item.state}
              </div>

              <p className="indian-state-capital-label">
                Select its capital city:
              </p>

              <div className="indian-state-capital-options">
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
                      className={`indian-state-capital-option ${optionClass}`}
                      disabled={showAnswers}
                      onClick={() =>
                        handleAnswerChange(index, option)
                      }
                    >
                      <span className="indian-state-capital-letter">
                        {String.fromCharCode(65 + optionIndex)}.
                      </span>
                      {option}
                    </button>
                  );
                })}
              </div>

              {showAnswers && (
                <div
                  className={`indian-state-capital-feedback ${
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
