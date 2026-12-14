import axios from "axios";

export function getErrorMessage(
  error: unknown,
  fallback = "خطایی رخ داد. دوباره تلاش کنید."
): string {
  if (axios.isAxiosError(error)) {
    const data = error.response?.data as
      | { message?: string; errors?: Record<string, string[]> }
      | undefined;
    if (data?.message) return data.message;
    const firstValidation = data?.errors && Object.values(data.errors)[0]?.[0];
    if (firstValidation) return firstValidation;
    if (!error.response) return "ارتباط با سرور برقرار نشد.";
  }
  return fallback;
}
