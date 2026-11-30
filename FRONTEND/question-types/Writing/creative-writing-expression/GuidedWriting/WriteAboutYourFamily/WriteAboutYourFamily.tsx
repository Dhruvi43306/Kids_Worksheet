"use client";

import "@/styles/worksheet.css";

export default function WriteAboutYourFamily({ data }: { data: any }) {
    const items = data?.items ?? [];

    return (
        <div className="wayf-container">
            <h2 className="wayf-title">
                {data?.title ?? "Write About Your Family"}
            </h2>

            <p className="wayf-instruction">
                {data?.instruction ?? "Write about your family."}
            </p>

            <div className="wayf-grid">
                {items.map((item: any, index: number) => (
                    <div className="wayf-card" key={index}>
                        <div className="wayf-number">
                            {index + 1}.
                        </div>

                        <div className="wayf-topic">
                            {item.topic}
                        </div>

                        {data?.showGuide && item.prompts?.length > 0 && (
                            <div className="wayf-prompts">
                                {item.prompts.map(
                                    (prompt: string, i: number) => (
                                        <div className="wayf-prompt" key={i}>
                                            {prompt}
                                        </div>
                                    )
                                )}
                            </div>
                        )}

                        {data?.showGuide && item.sentenceStarters?.length > 0 && (
                            <div className="wayf-starters">
                                {item.sentenceStarters.map(
                                    (starter: string, i: number) => (
                                        <div className="wayf-starter" key={i}>
                                            {starter}
                                        </div>
                                    )
                                )}
                            </div>
                        )}

                        <div className="wayf-lines">
                            {Array.from({
                                length: item.writingLines ?? 3
                            }).map((_, i) => (
                                <div className="wayf-line" key={i} />
                            ))}
                        </div>
                    </div>
                ))}
            </div>
        </div>
    );
}