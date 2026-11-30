"use client";

import "@/styles/worksheet.css"

export default function DescribePictureInOneSentence({
    data
}: {
    data: any;
}) {
    const items = data?.items ?? [];

    return (
        <div className="dpios-container">
            <h2 className="dpios-title">
                Describe the Picture
            </h2>

            <p className="dpios-instruction">
                Look at each picture and write one sentence.
            </p>

            <div className="dpios-grid">
                {items.map((item: any, index: number) => (
                    <div className="dpios-card" key={index}>
                        <div className="dpios-number">
                            {index + 1}.
                        </div>

                        <div className="dpios-picture">
                            {item.picture}
                        </div>

                        {item.showGuide && item.clues?.length > 0 && (
                            <div className="dpios-clues">
                                {item.clues.map(
                                    (clue: string, i: number) => (
                                        <span
                                            className="dpios-clue"
                                            key={i}
                                        >
                                            {clue}
                                        </span>
                                    )
                                )}
                            </div>
                        )}

                        <div className="dpios-lines">
                            {Array.from({
                                length: item.writingLines ?? 2
                            }).map((_, i) => (
                                <div
                                    className="dpios-line"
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