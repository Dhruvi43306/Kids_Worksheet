"use client";

import React from "react";
import type { QuestionRendererProps } from "@/renderer/QuestionRendererTypes";
import "@/styles/worksheet.css";

interface StateCapitalPairQuestion {
  state: string;
  capital: string;
  hint: string;
}

export default function FindIncorrectStateANDCapitalRelationships({
  data,
  showAnswers,
  userAnswer,
  onAnswerChange,
  correctAnswers,
}: QuestionRendererProps) {
  const questionData = data as typeof data & {
    instruction?: unknown;
    questions?: unknown;
  };

  const questions: StateCapitalPairQuestion[] =
    Array.isArray(questionData.questions)
      ? (questionData.questions as StateCapitalPairQuestion[])
      : [];

  const answers = Array.isArray(userAnswer) ? userAnswer : [];

  return (
    <div className="state-capital-pair-container">
      <p className="state-capital-pair-instruction">
        {String(
          questionData.instruction ||
            "Read each state and capital pair. Decide whether the pair is correct or incorrect."
        )}
      </p>

      {questions.map((item, index) => {
        const selectedAnswer = String(answers[index] || "");
        const correctAnswer = correctAnswers[index] || "";

        const isCorrect =
          selectedAnswer.trim().toLowerCase() ===
          correctAnswer.trim().toLowerCase();

        return (
          <div className="state-capital-pair-card" key={index}>
            <div className="state-capital-pair-header">
              <span className="state-capital-pair-number">
                Question {index + 1}
              </span>
              <span className="state-capital-pair-icon">🗺️</span>
            </div>

            <div className="state-capital-pair-details">
              <div className="state-capital-pair-item">
                <span className="state-capital-pair-label">
                  State
                </span>
                <h3>{item.state}</h3>
              </div>

              <div className="state-capital-pair-arrow">↔</div>

              <div className="state-capital-pair-item">
                <span className="state-capital-pair-label">
                  Capital
                </span>
                <h3>{item.capital}</h3>
              </div>
            </div>

            <div className="state-capital-pair-hint">
              <span>💡 Hint</span>
              <p>{item.hint}</p>
            </div>

            <p className="state-capital-pair-question">
              Is this state-capital pair correct?
            </p>

            <div className="state-capital-pair-options">
              {["Correct", "Incorrect"].map((option) => {
                const isSelected = selectedAnswer === option;
                const isCorrectOption =
                  correctAnswer.toLowerCase() === option.toLowerCase();

                let optionClass = "";

                if (showAnswers && isCorrectOption) {
                  optionClass = "state-capital-pair-option-correct";
                } else if (
                  showAnswers &&
                  isSelected &&
                  !isCorrect
                ) {
                  optionClass = "state-capital-pair-option-incorrect";
                } else if (!showAnswers && isSelected) {
                  optionClass = "state-capital-pair-option-selected";
                }

                return (
                  <button
                    type="button"
                    key={option}
                    disabled={showAnswers}
                    className={`state-capital-pair-option ${optionClass}`}
                    onClick={() => {
                      const updatedAnswers = [...answers];
                      updatedAnswers[index] = option;
                      onAnswerChange(updatedAnswers);
                    }}
                  >
                    {option}
                    {showAnswers && isCorrectOption && (
                      <span className="state-capital-pair-check">✓</span>
                    )}
                  </button>
                );
              })}
            </div>

            {showAnswers && (
              <div
                className={`state-capital-pair-feedback ${
                  isCorrect
                    ? "state-capital-pair-feedback-right"
                    : "state-capital-pair-feedback-wrong"
                }`}
              >
                {isCorrect
                  ? "✓ Correct! Well done!"
                  : `Correct answer: ${correctAnswer}`}
              </div>
            )}
          </div>
        );
      })}
    </div>
  );
}