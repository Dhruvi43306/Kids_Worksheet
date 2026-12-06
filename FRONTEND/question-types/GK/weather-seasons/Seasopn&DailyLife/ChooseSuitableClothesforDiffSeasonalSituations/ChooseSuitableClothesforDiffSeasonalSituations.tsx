
"use client";

import React from "react";
import type { QuestionRendererProps } from "@/renderer/QuestionRendererTypes";
import "@/styles/worksheet.css";

interface ParsedOption {
  letter: string;
  text: string;
}

const ChooseSuitableClothesforDiffSeasonalSituations: React.FC<
  QuestionRendererProps
> = ({
  question,
  data,
  userAnswer,
  onAnswerChange,
  showAnswers,
  correctAnswers,
}) => {
  const questionData = data as typeof data & {
    instruction?: unknown;
  };

  const questionText = String(question.questionText || "");

  // Extract options such as A. ..., B. ..., C. ...
  const optionRegex = /(?:^|\s)([A-D])\.\s*(.*?)(?=\s+[A-D]\.\s*|$)/g;

  const options: ParsedOption[] = [];

  let match: RegExpExecArray | null;

  while ((match = optionRegex.exec(questionText)) !== null) {
    options.push({
      letter: match[1],
      text: match[2].trim(),
    });
  }

  // Get the situation before the first option.
  const firstOptionIndex = questionText.search(/\s+[A-D]\.\s*/);

  const situation =
    firstOptionIndex >= 0
      ? questionText.substring(0, firstOptionIndex).trim()
      : questionText;

  const selectedAnswer = String(userAnswer || "");
  const correctAnswer = correctAnswers[0] || "";

  const isCorrect =
    selectedAnswer.trim().toLowerCase() ===
    correctAnswer.trim().toLowerCase();

  const getSeasonClass = (text: string) => {
    const normalized = text.toLowerCase();

    if (normalized.includes("summer")) return "summer";
    if (normalized.includes("winter")) return "winter";
    if (normalized.includes("autumn")) return "winter";
    if (normalized.includes("rain")) return "rainy";

    return "default";
  };

  const seasonMatch = situation.match(
    /\b(summer|winter|autumn|spring|rainy season)\b/i
  );

  const season = seasonMatch ? seasonMatch[0] : "";

  return (
    <div className="season-clothes-container">
      <p className="season-clothes-instruction">
        {String(
          questionData.instruction ||
            "Read the situation and choose the most suitable clothes."
        )}
      </p>

      <div className="season-clothes-card">
        <div className="season-clothes-header">
          <span className="season-clothes-number">
            Choose Suitable Clothes
          </span>

          {season && (
            <span
              className={`season-clothes-badge ${getSeasonClass(season)}`}
            >
              {season}
            </span>
          )}
        </div>

        <p className="season-clothes-situation">
          {situation}
        </p>

        <div className="season-clothes-options">
          {options.map((option) => {
            const optionValue = `${option.letter}. ${option.text}`;

            const isSelected = selectedAnswer === optionValue;
            const isCorrectOption = correctAnswer === optionValue;

            let optionClass = "season-clothes-option";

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
                key={option.letter}
                className={optionClass}
                disabled={showAnswers}
                onClick={() => onAnswerChange(optionValue)}
              >
                <strong>{option.letter}.</strong> {option.text}

                {showAnswers && isCorrectOption && <span> ✓</span>}

                {showAnswers && isSelected && !isCorrectOption && (
                  <span> ✗</span>
                )}
              </button>
            );
          })}
        </div>

        {showAnswers && (
          <p className="season-clothes-feedback">
            {isCorrect
              ? "Correct! Well done!"
              : `Correct answer: ${correctAnswer || "Not available"}`}
          </p>
        )}
      </div>
    </div>
  );
};

export default ChooseSuitableClothesforDiffSeasonalSituations;
