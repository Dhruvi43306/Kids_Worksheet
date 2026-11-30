"use client";

import "@/styles/worksheet.css";

export default function RearrangeLettersToMakeWords({
    data
}: {
    data: any
}) {
    const items = data?.items ?? [];

    return (
        <div className="rltmw-container">
            <h2 className="rltmw-title">Rearrange the Letters</h2>

            <p className="rltmw-instruction">
                Rearrange the letters to make the correct word.
            </p>

            <div className="rltmw-grid">
                {items.map((item: any, index: number) => (
                    <div className="rltmw-card" key={index}>
                        <div className="rltmw-number">
                            {index + 1}
                        </div>

                        <div className="rltmw-picture">
                            {item.picture}
                        </div>

                        <div className="rltmw-letters">
                            {item.scrambledLetters.map(
                                (letter: string, i: number) => (
                                    <span
                                        className="rltmw-letter"
                                        key={i}
                                    >
                                        {letter}
                                    </span>
                                )
                            )}
                        </div>

                        <div className="rltmw-writing">
                            {Array.from({
                                length: item.writingLines ?? 2
                            }).map((_, i) => (
                                <div
                                    className="rltmw-line"
                                    key={i}
                                />
                            ))}
                        </div>
                    </div>
                ))}
            </div>
        </div>
    );
}