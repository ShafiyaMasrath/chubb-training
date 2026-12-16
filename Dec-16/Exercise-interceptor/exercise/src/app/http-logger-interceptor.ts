
import { HttpInterceptorFn, HttpResponse } from '@angular/common/http';
import { tap } from 'rxjs';

export const httpLoggerInterceptor: HttpInterceptorFn = (req, next) => {

  // Capture request start time
  const startTime = Date.now();

  // Forward the HTTP request
  return next(req).pipe(

    // Capture the response
    tap((event) => {

      if (event instanceof HttpResponse) {

        // Calculate execution time
        const endTime = Date.now();
        const executionTime = endTime - startTime;

        // Display details in console
        console.log(
          `${req.method} ${req.urlWithParams} completed in ${executionTime} ms`
        );
      }

    })

  );
};
