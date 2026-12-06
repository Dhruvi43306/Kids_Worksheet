
"use client";

import React from "react";
import type { QuestionRendererProps } from "@/renderer/QuestionRendererTypes";
import "@/styles/worksheet.css";

const ClassifyFoodsBasedonSeasonalAvailability: React.FC<
  QuestionRendererProps
> = ({
  data,
  userAnswer,
  onAnswerChange,
  showAnswers,
  correctAnswers,
}) => {
  const questionData = data as typeof data & {
    instruction?: unknown;
    foods?: unknown;
    seasons?: unknown;
  };

  const foods: string[] = Array.isArray(questionData.foods)
    ? questionData.foods.map((food: unknown) => String(food))
    : [];

  const categories: string[] = Array.isArray(questionData.seasons)
    ? questionData.seasons.map((season: unknown) => String(season))
    : [];

  const currentAnswers: Record<number, string> =
    userAnswer &&
    typeof userAnswer === "object" &&
    !Array.isArray(userAnswer)
      ? userAnswer as Record<number, string>
      : {};

  // Convert the grouped correct answer into food-to-season mapping.
  const correctAnswerText = correctAnswers?.[0] || "";

  const correctSeasonByFood: Record<string, string> = {};

  const answerGroups = correctAnswerText.split(".");

  answerGroups.forEach((group) => {
    const separatorIndex = group.indexOf(":");

    if (separatorIndex === -1) return;

    const season = group.substring(0, separatorIndex).trim();

    const seasonFoods = group
      .substring(separatorIndex + 1)
      .split(",")
      .map((food) => food.trim().toLowerCase());

    seasonFoods.forEach((food) => {
      if (food) {
        correctSeasonByFood[food] = season;
      }
    });
  });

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
    if (normalized.includes("autumn")) return "winter";
    if (normalized.includes("spring")) return "default";

    return "default";
  };

  return (
    <div className="season-food-container">
      <p className="season-food-instruction">
        {String(
          questionData.instruction ||
            "Choose the season in which each food is commonly available."
        )}
      </p>

      <div className="season-food-category-list">
        {categories.map((category, index) => (
          <span
            key={index}
            className={`season-food-category ${getSeasonClass(category)}`}
          >
            {category}
          </span>
        ))}
      </div>

      <div className="season-food-grid">
        {foods.map((food, index) => {
          const selected = currentAnswers[index] || "";

          const correct =
            correctSeasonByFood[food.toLowerCase()] || "";

          const isCorrect =
            selected.trim().toLowerCase() ===
            correct.trim().toLowerCase();

          return (
            <div className="season-food-card" key={index}>
              <div className="season-food-number">
                Food {index + 1}
              </div>

              <h4 className="season-food-name">{food}</h4>

              <label className="season-food-label">
                Select its season
              </label>

              <select
                value={selected}
                onChange={(event) =>
                  handleAnswer(index, event.target.value)
                }
                disabled={showAnswers}
                className={
                  showAnswers
                    ? isCorrect
                      ? "season-food-select correct"
                      : "season-food-select incorrect"
                    : "season-food-select"
                }
              >
                <option value="">Choose a season</option>

                {categories.map((category, categoryIndex) => (
                  <option key={categoryIndex} value={category}>
                    {category}
                  </option>
                ))}
              </select>

              {showAnswers && (
                <p className="season-food-feedback">
                  {isCorrect
                    ? "Correct! ✓"
                    : `Correct answer: ${correct || "Not available"} ✗`}
                </p>
              )}
            </div>
          );
        })}
      </div>
    </div>
  );
};

export default ClassifyFoodsBasedonSeasonalAvailability;
