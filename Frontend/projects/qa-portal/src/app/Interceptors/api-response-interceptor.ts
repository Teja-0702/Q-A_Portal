// interceptors/api-response.interceptor.ts
import { Injectable } from '@angular/core';
import {
  HttpRequest,
  HttpHandler,
  HttpEvent,
  HttpInterceptor,
  HttpErrorResponse,
  HttpResponse
} from '@angular/common/http';
import { Observable, throwError } from 'rxjs';
import { map, catchError } from 'rxjs/operators';
import { ApiResponse } from '../Types/ApiResponse';

@Injectable()
export class ApiResponseInterceptor implements HttpInterceptor {
  
  intercept(
    request: HttpRequest<unknown>,
    next: HttpHandler
  ): Observable<HttpEvent<unknown>> {
    
    return next.handle(request).pipe(
      // Handle successful responses
      map((event: any) => {
        // Only process HttpResponse events (not progress events, etc.)
        if (event instanceof HttpResponse && event.body) {
          // Check if this is our standardized API response
          if (typeof event.body === 'object' && 
              'data' in event.body && 
              'statusCode' in event.body && 
              'errorList' in event.body) {
            
            const apiResponse: ApiResponse<any> = event.body;
            
            // If there are errors, keep the full response so components can handle them
            if (apiResponse.errorList && apiResponse.errorList.length > 0) {
              return event; // Return full ApiResponse with errors
            }
            
            // No errors - return only the data in a new HttpResponse
            return event.clone({
              body: apiResponse.data
            });
          }
        }
        // Not our standardized response - return as-is
        return event;
      }),
        catchError((error: HttpErrorResponse) => {
        if (error.error instanceof ErrorEvent) {
          // Client-side error (network issue, etc.)
          console.error('Client-side error:', error.error.message);
        } else {
          // Server-side error
          console.error(
            `Backend returned code ${error.status}, ` +
            `body was: ${JSON.stringify(error.error)}`
          );
        }
        
        // Return the error to be handled by the component
        return throwError(() => error);
      })
    );
  }
}