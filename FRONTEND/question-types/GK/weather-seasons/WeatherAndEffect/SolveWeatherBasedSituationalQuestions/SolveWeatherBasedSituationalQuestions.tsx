"use client";

import React from "react";
import type { QuestionRendererProps } from "@/renderer/QuestionRendererTypes";
import "@/styles/worksheet.css";

interface WeatherSituationQuestion {
  weatherCondition: string;
  situation: string;
  question: string;
  options: string[];
}

export default function SolveWeatherBasedSituationalQuestions({
  data,
  showAnswers,
  userAnswer,
  onAnswerChange,
  correctAnswers,
}: QuestionRendererProps) {
 const questions: WeatherSituationQuestion[] =
    "questions" in data && Array.isArray(data.questions)
      ? (data.questions as WeatherSituationQuestion[])
      : [];


  const answers = Array.isArray(userAnswer) ? userAnswer : [];

  return (
    <div className="weather-solve-container">
      <p className="weather-solve-instruction">
        {String(
            (data as typeof data & { instruction?: unknown }).instruction ||
            "Read each weather situation and choose the safest and best solution."
        )}
      </p>

      {questions.map((item, index) => {
        const selectedAnswer = answers[index] || "";
        const correctAnswer = correctAnswers[index] || "";
        const isCorrect = selectedAnswer === correctAnswer;

        return (
          <div className="weather-solve-card" key={index}>
            <div className="weather-solve-header">
              <span className="weather-solve-number">
                Question {index + 1}
              </span>

              <span className="weather-solve-condition">
                {item.weatherCondition}
              </span>
            </div>

            <div className="weather-solve-situation">
              <span className="weather-solve-label">Situation</span>
              <p>{item.situation}</p>
            </div>

            <h4 className="weather-solve-question">
              {item.question}
            </h4>

            <div className="weather-solve-options">
              {item.options.map((option, optionIndex) => {
                const selected = selectedAnswer === option;
                const correct = showAnswers && option === correctAnswer;

                return (
                  <button
                    type="button"
                    key={optionIndex}
                    disabled={showAnswers}
                    className={`weather-solve-option ${
                      selected ? "selected" : ""
                    } ${correct ? "correct" : ""} ${
                      showAnswers && selected && !isCorrect
                        ? "incorrect"
                        : ""
                    }`}
                    onClick={() => {
                      if (showAnswers) return;

                      const updatedAnswers = [...answers];
                      updatedAnswers[index] = option;
                      onAnswerChange(updatedAnswers);
                    }}
                  >
                    <span className="weather-solve-option-letter">
                      {String.fromCharCode(65 + optionIndex)}
                    </span>

                    <span>{option}</span>

                    {correct && (
                      <span className="weather-solve-mark">✓</span>
                    )}

                    {showAnswers && selected && !isCorrect && (
                      <span className="weather-solve-mark">✗</span>
                    )}
                  </button>
                );
              })}
            </div>

            {showAnswers && (
              <p
                className={`weather-solve-feedback ${
                  isCorrect ? "right" : "wrong"
                }`}
              >
                {isCorrect
                  ? "Correct! Well done."
                  : `Correct answer: ${correctAnswer}`}
              </p>
            )}
          </div>
        );
      })}
    </div>
  );
}