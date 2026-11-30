"use client";

import "@/styles/worksheet.css";

export default function CompleteMissingLettersInWords({
    data
}: {
    data: any
}) {
    const items = data?.items ?? [];

    return (
        <div className="cmliw-container">
            <h2 className="cmliw-title">Complete the Missing Letters</h2>

            <p className="cmliw-instruction">
                Look at the picture and fill in the missing letters.
            </p>

            <div className="cmliw-grid">
                {items.map((item: any, index: number) => (
                    <div className="cmliw-card" key={index}>
                        <div className="cmliw-number">
                            {index + 1}
                        </div>

                        <div className="cmliw-picture">
                            {item.picture}
                        </div>

                        <div className="cmliw-word">
                            {item.incompleteWord.split("").map(
                                (letter: string, i: number) => (
                                    <span
                                        className={`cmliw-letter ${
                                            letter === "_"
                                                ? "cmliw-blank"
                                                : ""
                                        }`}
                                        key={i}
                                    >
                                        {letter === "_" ? "" : letter}
                                    </span>
                                )
                            )}
                        </div>

                        <div className="cmliw-line" />
                    </div>
                ))}
            </div>
        </div>
    );
}