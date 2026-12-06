"use client";

import React from "react";
import type { QuestionRendererProps } from "@/renderer/QuestionRendererTypes";
import "@/styles/worksheet.css";

interface VehicleFeatureAnswer {
  transportMode?: string;
  purpose?: string;
  powerSource?: string;
}

interface VehicleFeatureAnswers {
  [index: number]: VehicleFeatureAnswer;
}

const categories: Record<keyof VehicleFeatureAnswer, string[]> = {
  transportMode: ["Land", "Water", "Air"],
  purpose: ["Personal", "Public", "Emergency"],
  powerSource: ["Human-powered", "Fuel-powered", "Electric"],
};

const featureLabels: Record<keyof VehicleFeatureAnswer, string> = {
  transportMode: "Transport Mode",
  purpose: "Purpose",
  powerSource: "Power Source",
};

const ClassifyVehiclesByMultipleTransportFeatures: React.FC<
  QuestionRendererProps
> = ({
  data,
  userAnswer,
  onAnswerChange,
  showAnswers,
  question,
}) => {
  const questionData = data as typeof data & {
    vehicles?: unknown;
    instruction?: unknown;
  };
  const vehicles: string[] = Array.isArray(questionData.vehicles)
    ? questionData.vehicles.map((vehicle: unknown) => String(vehicle))
    : [];

  const currentAnswers: VehicleFeatureAnswers =
    userAnswer && typeof userAnswer === "object" ? userAnswer : {};

  // Read the original JSON answer because it contains objects.
  let answers: VehicleFeatureAnswer[] = [];

  try {
    const parsed: unknown = JSON.parse(question.correctAnswer || "[]");

    if (Array.isArray(parsed)) {
      answers = parsed as VehicleFeatureAnswer[];
    }
  } catch {
    answers = [];
  }

  const handleChange = (
    index: number,
    feature: keyof VehicleFeatureAnswer,
    value: string
  ) => {
    onAnswerChange({
      ...currentAnswers,
      [index]: {
        ...(currentAnswers[index] || {}),
        [feature]: value,
      },
    });
  };

  return (
    <div className="vehicle-feature-classify">
      <p className="vehicle-feature-instruction">
        {String(questionData.instruction || "Classify each vehicle.")}
      </p>

      <div className="vehicle-feature-legend">
        {(Object.entries(categories) as [
          keyof VehicleFeatureAnswer,
          string[]
        ][]).map(([feature, options]) => (
          <div className="vehicle-feature-legend-item" key={feature}>
            <strong>{featureLabels[feature]}</strong>
            <span>{options.join(" / ")}</span>
          </div>
        ))}
      </div>

      {vehicles.map((vehicle, index) => {
        const vehicleAnswer = currentAnswers[index] || {};
        const correct = answers[index] || {};

        return (
          <div className="vehicle-feature-card" key={index}>
            <h4>
              {index + 1}. {vehicle}
            </h4>

            {(Object.entries(categories) as [
              keyof VehicleFeatureAnswer,
              string[]
            ][]).map(([feature, options]) => {
              const selected = vehicleAnswer[feature] || "";
              const correctValue = correct[feature] || "";

              const isCorrect = selected === correctValue;

              return (
                <div className="vehicle-feature-field" key={feature}>
                  <label>{featureLabels[feature]}</label>

                  <select
                    value={selected}
                    onChange={(event) =>
                      handleChange(index, feature, event.target.value)
                    }
                    disabled={showAnswers}
                    className={
                      showAnswers
                        ? isCorrect
                          ? "vehicle-feature-select correct"
                          : "vehicle-feature-select incorrect"
                        : "vehicle-feature-select"
                    }
                  >
                    <option value="">Select an answer</option>

                    {options.map((option) => (
                      <option key={option} value={option}>
                        {option}
                      </option>
                    ))}
                  </select>

                  {showAnswers && (
                    <p className="vehicle-feature-correct">
                      Correct answer: {correctValue || "Not available"}
                      {isCorrect ? " ✓" : " ✗"}
                    </p>
                  )}
                </div>
              );
            })}
          </div>
        );
      })}
    </div>
  );
};

export default ClassifyVehiclesByMultipleTransportFeatures;