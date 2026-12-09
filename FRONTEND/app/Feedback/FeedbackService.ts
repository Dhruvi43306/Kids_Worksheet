
const API_BASE_URL = (
  process.env.NEXT_PUBLIC_API_URL || "http://localhost:5185"
).trim().replace(/\/+$/, "");

export interface UserFeedbackRequest {
  name: string;
  email: string;
  userRole: string;
  rating: number;
  feedbackCategory: string;
  message: string;
}

export interface ApiResponse<T> {
  success: boolean;
  message: string;
  data: T | null;
  errors: string[];
}

export async function submitFeedback(
  feedback: UserFeedbackRequest
): Promise<ApiResponse<UserFeedbackRequest>> {
  const response = await fetch(`${API_BASE_URL}/api/UserFeedback`, {
    method: "POST",
    headers: {
      "Content-Type": "application/json",
    },
    body: JSON.stringify(feedback),
  });

  const result: ApiResponse<UserFeedbackRequest> = await response.json();

  if (!response.ok || !result.success) {
    throw new Error(
      result.errors?.join(", ") ||
      result.message ||
      "Unable to submit feedback. Please try again."
    );
  }

  return result;
}
