
"use client";

import React from "react";
import type { QuestionRendererProps } from "@/renderer/QuestionRendererTypes";
import "@/styles/worksheet.css";

const SolveSeasonalPlanningQuestions: React.FC<QuestionRendererProps> = ({
  question,
  data,
  userAnswer,
  onAnswerChange,
  showAnswers,
  correctAnswers,
}) => {
  const questionData = data as typeof data & {
    instruction?: unknown;
    options?: unknown;
    season?: unknown;
  };

  const situation = String(question.questionText || "");

  const options: string[] = Array.isArray(questionData.options)
    ? questionData.options.map((option: unknown) => String(option))
    : [];

  const correctAnswer = correctAnswers[0] || "";

  const currentAnswer =
    userAnswer &&
    typeof userAnswer === "object" &&
    !Array.isArray(userAnswer)
      ? userAnswer as Record<number, string>
      : {};

  const selected = currentAnswer[0] || "";

  const isCorrect =
    selected.trim().toLowerCase() ===
    correctAnswer.trim().toLowerCase();

  const getSeasonClass = (season: string) => {
    const normalized = season.toLowerCase();

    if (normalized.includes("summer")) return "summer";
    if (normalized.includes("winter")) return "winter";
    if (normalized.includes("rain")) return "rainy";
    if (normalized.includes("autumn")) return "winter";

    return "default";
  };

  const seasonMatch = situation.match(
    /\b(summer|winter|spring|autumn|rainy season)\b/i
  );

  const season = String(
    questionData.season ||
    (seasonMatch ? seasonMatch[0] : "")
  );

  const handleAnswer = (answer: string) => {
    onAnswerChange({
      ...currentAnswer,
      0: answer,
    });
  };

  return (
    <div className="season-planning-container">
      <p className="season-planning-instruction">
        {String(
          questionData.instruction ||
            "Read each seasonal situation and choose the best answer."
        )}
      </p>

      <div className="season-planning-card">
        <div className="season-planning-header">
          <span className="season-planning-number">
            Question
          </span>

          {season && (
            <span
              className={`season-planning-season ${getSeasonClass(season)}`}
            >
              {season}
            </span>
          )}
        </div>

        <p className="season-planning-situation">
          {situation}
        </p>

        <div className="season-planning-options">
          {options.map((option, optionIndex) => {
            const isSelected = selected === option;
            const isCorrectOption =
              option.trim().toLowerCase() ===
              correctAnswer.trim().toLowerCase();

            let optionClass = "season-planning-option";

            if (showAnswers && isCorrectOption) {
              optionClass += " correct";
            } else if (
              showAnswers &&
              isSelected &&
              !isCorrectOption
            ) {
              optionClass += " incorrect";
            } else if (isSelected) {
              optionClass += " selected";
            }

            return (
              <button
                type="button"
                key={optionIndex}
                className={optionClass}
                onClick={() => handleAnswer(option)}
                disabled={showAnswers}
              >
                <span className="season-planning-option-letter">
                  {String.fromCharCode(65 + optionIndex)}
                </span>

                <span>{option}</span>

                {showAnswers && isCorrectOption && <span>✓</span>}

                {showAnswers && isSelected && !isCorrectOption && (
                  <span>✗</span>
                )}
              </button>
            );
          })}
        </div>

        {showAnswers && (
          <p className="season-planning-feedback">
            {isCorrect
              ? "Correct! Well done!"
              : `Correct answer: ${correctAnswer || "Not available"}`}
          </p>
        )}
      </div>
    </div>
  );
};

export default SolveSeasonalPlanningQuestions;
