"use client";

import "@/styles/worksheet.css";

export default function DescribeWhatYouSee({ data }: { data: any }) {
    const items = data?.items ?? [];

    return (
        <div className="dwys-container">
            <h2 className="dwys-title">Describe What You See</h2>

            <p className="dwys-instruction">
                Observe the picture carefully and describe what you see.
            </p>

            <div className="dwys-grid">
                {items.map((item: any, index: number) => (
                    <div className="dwys-card" key={index}>
                        <div className="dwys-number">{index + 1}.</div>

                        <div className="dwys-picture">
                            {item.picture}
                        </div>

                        {item.showGuide && item.observationClues?.length > 0 && (
                            <div className="dwys-observations">
                                <div className="dwys-observation-title">
                                    Look for:
                                </div>

                                <ul className="dwys-observation-list">
                                    {item.observationClues.map(
                                        (clue: string, i: number) => (
                                            <li key={i}>{clue}</li>
                                        )
                                    )}
                                </ul>
                            </div>
                        )}

                        <div className="dwys-lines">
                            {Array.from({
                                length: item.writingLines ?? 3
                            }).map((_, i) => (
                                <div className="dwys-line" key={i} />
                            ))}
                        </div>
                    </div>
                ))}
            </div>
        </div>
    );
}