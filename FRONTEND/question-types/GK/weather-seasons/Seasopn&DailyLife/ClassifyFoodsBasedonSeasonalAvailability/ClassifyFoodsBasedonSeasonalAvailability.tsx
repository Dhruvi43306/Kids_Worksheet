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
  const foodData = (data as typeof data & { foods?: unknown }).foods;
  const foods: string[] = Array.isArray(foodData)
    ? foodData.map((food: unknown) => String(food))
    : [];

  const categoryData = (data as typeof data & { categories?: unknown })
    .categories;
  const categories: string[] = Array.isArray(categoryData)
    ? categoryData.map((category: unknown) => String(category))
    : ["Summer", "Winter", "Rainy"];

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
    <div className="season-food-container">
      <p className="season-food-instruction">
        {String(
          (data as typeof data & { instruction?: unknown }).instruction ||
            "Choose the season in which each food is commonly available."
        )}
      </p>

      <div className="season-food-category-list">
        {categories.map((category) => (
          <span
            key={category}
            className={`season-food-category ${getSeasonClass(category)}`}
          >
            {category}
          </span>
        ))}
      </div>

      <div className="season-food-grid">
        {foods.map((food, index) => {
          const selected = currentAnswers[index] || "";
          const correct = answers[index] || "";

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
                    ? selected === correct
                      ? "season-food-select correct"
                      : "season-food-select incorrect"
                    : "season-food-select"
                }
              >
                <option value="">Choose a season</option>

                {categories.map((category) => (
                  <option key={category} value={category}>
                    {category}
                  </option>
                ))}
              </select>

              {showAnswers && (
                <p className="season-food-feedback">
                  Correct answer: {correct || "Not available"}
                  {selected === correct ? " ✓" : " ✗"}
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