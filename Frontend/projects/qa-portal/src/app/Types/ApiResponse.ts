// Generic response interface
export interface ApiResponse<T> {
  data: T;
  statusCode: number;
  errorList: string[];
}

// For responses without data (you can use ApiResponse<null> or this)
export interface ApiErrorResponse {
  data: null;
  statusCode: number;
  errorList: string[];
}