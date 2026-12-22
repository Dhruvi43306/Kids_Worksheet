import "server-only";

import type { WorksheetTopic } from "@/app/worksheets/types";
import snapshot from "../data/math-topics.json";

type TopicsResponse = {
  success: boolean;
  data: WorksheetTopic[];
};

function getSnapshotTopics(): WorksheetTopic[] {
  return snapshot.data.map((topic) => ({ ...topic, isActive: true }));
}

export async function getMathTopics(): Promise<WorksheetTopic[]> {
  const apiUrl = process.env.NEXT_PUBLIC_API_URL?.replace(/\/$/, "");

  if (!apiUrl) {
    console.error("Math topics: API URL is missing.");
    return getSnapshotTopics();
  }

  const url = `${apiUrl}/api/WorkSheetTopic/subject/math`;

  try {
    const response = await fetch(url, {
      headers: {
        Accept: "application/json",
      },
      next: {
        revalidate: 300,
      },
      signal: AbortSignal.timeout(20000),
    });

    if (!response.ok) {
      console.error("Math API failed:", {
        status: response.status,
        retryAfter: response.headers.get("retry-after"),
        requestId: response.headers.get("x-request-id"),
        time: new Date().toISOString(),
      });

      return getSnapshotTopics();
    }

    const result: TopicsResponse = await response.json();

    if (!result.success || !Array.isArray(result.data)) {
      throw new Error("Invalid Math topics response.");
    }

    return result.data;
  } catch (error) {
    console.error("Math topics: using saved snapshot.", error);

    return getSnapshotTopics();
  }
}