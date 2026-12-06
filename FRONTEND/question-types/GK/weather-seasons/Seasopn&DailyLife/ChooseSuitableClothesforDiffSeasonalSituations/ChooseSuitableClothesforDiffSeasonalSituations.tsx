"use client";

import React from "react";
import type { QuestionRendererProps } from "@/renderer/QuestionRendererTypes";
import "@/styles/worksheet.css";

interface SeasonalClothingQuestion {
  season?: string;
  situation?: string;
  options?: string[];
}

const ChooseSuitableClothesforDiffSeasonalSituations: React.FC<
  QuestionRendererProps
> = ({
  data,
  userAnswer,
  onAnswerChange,
  showAnswers,
  correctAnswers,
}) => {
  const questions: SeasonalClothingQuestion[] =
    "questions" in data && Array.isArray(data.questions)
      ? (data.questions as SeasonalClothingQuestion[])
      : [];

  const answers = correctAnswers || [];

  const currentAnswers: Record<number, string> =
    userAnswer && typeof userAnswer === "object" ? userAnswer : {};

  const handleAnswer = (index: number, answer: string) => {
    onAnswerChange({
      ...currentAnswers,
      [index]: answer,
    });
  };

  const getSeasonClass = (season: string) => {
    const normalized = season.toLowerCase();

    if (normalized.includes("summer")) return "summer";
    if (normalized.includes("winter")) return "winter";
    if (normalized.includes("rain")) return "rainy";

    return "default";
  };

  return (
    <div className="season-clothes-container">
      <p className="season-clothes-instruction">
        {String(
          ("instruction" in data ? data.instruction : undefined) ||
            "Read each situation and choose the most suitable clothes."
        )}
      </p>

      {questions.map((item, index) => {
        const selected = currentAnswers[index] || "";
        const correct = answers[index] || "";

        return (
          <div className="season-clothes-card" key={index}>
            <div className="season-clothes-header">
              <span className="season-clothes-number">
                Question {index + 1}
              </span>

              {item.season && (
                <span
                  className={`season-clothes-badge ${getSeasonClass(
                    item.season
                  )}`}
                >
                  {item.season}
                </span>
              )}
            </div>

            <p className="season-clothes-situation">
              {String(item.situation || "")}
            </p>

            <div className="season-clothes-options">
              {(Array.isArray(item.options) ? item.options : []).map(
                (option) => {
                  const isSelected = selected === option;
                  const isCorrect = correct === option;

                  let optionClass = "season-clothes-option";

                  if (showAnswers && isCorrect) {
                    optionClass += " correct";
                  } else if (showAnswers && isSelected && !isCorrect) {
                    optionClass += " incorrect";
                  } else if (isSelected) {
                    optionClass += " selected";
                  }

                  return (
                    <button
                      type="button"
                      key={option}
                      className={optionClass}
                      onClick={() => handleAnswer(index, option)}
                      disabled={showAnswers}
                    >
                      {option}

                      {showAnswers && isCorrect && <span> ✓</span>}
                      {showAnswers && isSelected && !isCorrect && (
                        <span> ✗</span>
                      )}
                    </button>
                  );
                }
              )}
            </div>

            {showAnswers && (
              <p className="season-clothes-feedback">
                Correct answer: {correct || "Not available"}
              </p>
            )}
          </div>
        );
      })}
    </div>
  );
};

export default ChooseSuitableClothesforDiffSeasonalSituations;