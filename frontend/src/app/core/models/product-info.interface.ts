import { ProductReview } from './product-review.interface';

export interface ProductInfo {
    id: number;
    name: string;
    description: string;
    price: number;
    imageFileNames: string[];
    reviews?: ProductReview[];
}
