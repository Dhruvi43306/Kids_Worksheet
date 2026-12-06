"use client";

import React from "react";
import type { QuestionRendererProps } from "@/renderer/QuestionRendererTypes";
import "@/styles/worksheet.css";

interface StateCapitalPair {
  state: string;
  capital: string;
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
    pairs?: unknown;
  };

  const questions = Array.isArray(questionData.questions)
    ? (questionData.questions as { pairs?: unknown }[])
    : [{ pairs: questionData.pairs }];

  const answers = Array.isArray(userAnswer) ? userAnswer : [userAnswer];

  return (
    <div className="state-capital-pair-container">
      <p className="state-capital-pair-instruction">
        {String(
          questionData.instruction ||
            "Find the incorrect state and capital pair."
        )}
      </p>

      {questions.map((item, index) => {
        const pairs: StateCapitalPair[] = Array.isArray(item.pairs)
          ? (item.pairs as StateCapitalPair[])
          : [];

        const selectedAnswer = String(answers[index] || "");
        const correctAnswer =
          correctAnswers[index] || correctAnswers[0] || "";

        // The API answer starts with the incorrect pair,
        // followed by an explanation in parentheses.
        const correctPair = correctAnswer.split(" (")[0].trim();

        const isCorrect =
          selectedAnswer.trim().toLowerCase() ===
          correctPair.toLowerCase();

        return (
          <div className="state-capital-pair-card" key={index}>
            <div className="state-capital-pair-header">
              <span className="state-capital-pair-number">
                Find the incorrect pair
              </span>
              <span className="state-capital-pair-icon">🗺️</span>
            </div>

            <div className="state-capital-pair-options">
              {pairs.map((pair, pairIndex) => {
                const pairLabel = `${pair.state} - ${pair.capital}`;
                const isSelected = selectedAnswer === pairLabel;
                const isCorrectPair =
                  pairLabel.trim().toLowerCase() ===
                  correctPair.toLowerCase();

                let optionClass = "";

                if (showAnswers && isCorrectPair) {
                  optionClass = "state-capital-pair-option-correct";
                } else if (
                  showAnswers &&
                  isSelected &&
                  !isCorrectPair
                ) {
                  optionClass = "state-capital-pair-option-incorrect";
                } else if (!showAnswers && isSelected) {
                  optionClass = "state-capital-pair-option-selected";
                }

                return (
                  <button
                    type="button"
                    key={pairIndex}
                    disabled={showAnswers}
                    className={`state-capital-pair-option ${optionClass}`}
                    onClick={() => {
                      const updatedAnswers = [...answers];
                      updatedAnswers[index] = pairLabel;
                      onAnswerChange(updatedAnswers);
                    }}
                  >
                    <span>{pair.state}</span>
                    <span> — </span>
                    <span>{pair.capital}</span>

                    {showAnswers && isCorrectPair && (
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