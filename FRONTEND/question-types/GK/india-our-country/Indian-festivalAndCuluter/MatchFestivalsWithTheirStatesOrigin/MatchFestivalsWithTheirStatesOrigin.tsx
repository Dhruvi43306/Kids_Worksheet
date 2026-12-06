
"use client";

import React from "react";
import type { QuestionRendererProps } from "@/renderer/QuestionRendererTypes";
import "@/styles/worksheet.css";

interface FestivalStateQuestion {
  festival?: string;
  options?: string[];
}

export default function MatchFestivalsWithTheirStatesOrigin({
  data,
  showAnswers,
  userAnswer,
  onAnswerChange,
  correctAnswers,
}: QuestionRendererProps) {
  const questionData = data as typeof data & {
    instruction?: unknown;
    questions?: unknown;
    festival?: unknown;
    options?: unknown;
  };

  const questions: FestivalStateQuestion[] =
    Array.isArray(questionData.questions)
      ? (questionData.questions as FestivalStateQuestion[])
      : [
          {
            festival: String(questionData.festival || ""),
            options: Array.isArray(questionData.options)
              ? (questionData.options as string[])
              : [],
          },
        ];

  const answers: string[] = Array.isArray(userAnswer)
    ? userAnswer
    : [];

  return (
    <div className="festival-state-container">
      <p className="festival-state-instruction">
        {String(
          questionData.instruction ||
            "Read each festival name and select the state especially associated with it."
        )}
      </p>

      {questions.map((item, index) => {
        const selectedAnswer = String(answers[index] || "");

        const correctAnswer =
          correctAnswers[index] || correctAnswers[0] || "";

        const isCorrect =
          selectedAnswer.trim().toLowerCase() ===
          correctAnswer.trim().toLowerCase();

        return (
          <div className="festival-state-card" key={index}>
            <div className="festival-state-header">
              <span className="festival-state-number">
                Question {index + 1}
              </span>
              <span className="festival-state-icon">🪔</span>
            </div>

            <div className="festival-state-festival">
              <span className="festival-state-label">
                Festival
              </span>
              <h3>{item.festival}</h3>
            </div>

            <p className="festival-state-question">
              Which state is especially associated with this festival?
            </p>

            <div className="festival-state-options">
              {(item.options || []).map((option, optionIndex) => {
                const isSelected = selectedAnswer === option;

                const isCorrectOption =
                  option.trim().toLowerCase() ===
                  correctAnswer.trim().toLowerCase();

                let optionClass = "";

                if (showAnswers && isCorrectOption) {
                  optionClass = "festival-state-option-correct";
                } else if (
                  showAnswers &&
                  isSelected &&
                  !isCorrect
                ) {
                  optionClass = "festival-state-option-incorrect";
                } else if (!showAnswers && isSelected) {
                  optionClass = "festival-state-option-selected";
                }

                return (
                  <button
                    type="button"
                    key={optionIndex}
                    disabled={showAnswers}
                    className={`festival-state-option ${optionClass}`}
                    onClick={() => {
                      const updatedAnswers = [...answers];
                      updatedAnswers[index] = option;
                      onAnswerChange(updatedAnswers);
                    }}
                  >
                    <span className="festival-state-option-letter">
                      {String.fromCharCode(65 + optionIndex)}
                    </span>

                    <span>{option}</span>

                    {showAnswers && isCorrectOption && (
                      <span className="festival-state-check">✓</span>
                    )}
                  </button>
                );
              })}
            </div>

            {showAnswers && (
              <div
                className={`festival-state-feedback ${
                  isCorrect
                    ? "festival-state-feedback-right"
                    : "festival-state-feedback-wrong"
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
