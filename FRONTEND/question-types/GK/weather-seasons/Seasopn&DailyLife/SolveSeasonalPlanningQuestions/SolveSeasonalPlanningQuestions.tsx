"use client";

import React from "react";
import type { QuestionRendererProps } from "@/renderer/QuestionRendererTypes";
import "@/styles/worksheet.css";

interface SeasonalPlanningQuestion {
  season?: string;
  situation?: string;
  options?: string[];
}

const SolveSeasonalPlanningQuestions: React.FC<QuestionRendererProps> = ({
  data,
  userAnswer,
  onAnswerChange,
  showAnswers,
  correctAnswers,
}) => {
  const questionData = data as QuestionRendererProps["data"] & {
    questions?: unknown;
  };
  const questions: SeasonalPlanningQuestion[] = Array.isArray(
    questionData.questions,
  )
    ? (questionData.questions as SeasonalPlanningQuestion[])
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
    <div className="season-planning-container">
      <p className="season-planning-instruction">
        {String(
          (data as typeof data & { instruction?: unknown }).instruction  ||
            "Read each seasonal situation and choose the best answer.",
        )}
      </p>

      {questions.map((item, index) => {
        const selected = currentAnswers[index] || "";
        const correct = answers[index] || "";

        return (
          <div className="season-planning-card" key={index}>
            <div className="season-planning-header">
              <span className="season-planning-number">
                Question {index + 1}
              </span>

              {item.season && (
                <span
                  className={`season-planning-season ${getSeasonClass(
                    item.season,
                  )}`}
                >
                  {item.season}
                </span>
              )}
            </div>

            <p className="season-planning-situation">
              {String(item.situation || "")}
            </p>

            <div className="season-planning-options">
              {(Array.isArray(item.options) ? item.options : []).map(
                (option, optionIndex) => {
                  const isSelected = selected === option;
                  const isCorrect = correct === option;

                  let optionClass = "season-planning-option";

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
                      key={optionIndex}
                      className={optionClass}
                      onClick={() => handleAnswer(index, option)}
                      disabled={showAnswers}
                    >
                      <span className="season-planning-option-letter">
                        {String.fromCharCode(65 + optionIndex)}
                      </span>

                      <span>{option}</span>

                      {showAnswers && isCorrect && <span>✓</span>}
                      {showAnswers && isSelected && !isCorrect && (
                        <span>✗</span>
                      )}
                    </button>
                  );
                },
              )}
            </div>

            {showAnswers && (
              <p className="season-planning-feedback">
                Correct answer: {correct || "Not available"}
              </p>
            )}
          </div>
        );
      })}
    </div>
  );
};

export default SolveSeasonalPlanningQuestions;
