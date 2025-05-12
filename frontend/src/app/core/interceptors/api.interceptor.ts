import { HttpInterceptorFn } from '@angular/common/http';
import { environment } from '../../../environments/environment.development';

export const apiInterceptor: HttpInterceptorFn = (req, next) => {
  // Add any common headers here
  const modifiedReq = req.clone({
    headers: req.headers
      .set('Accept', 'application/json')
      .set('Content-Type', 'application/json')
  });

  return next(modifiedReq);
};
