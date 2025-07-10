import { ProductReview } from './product-review.interface';

export interface ProductInfo {
    id: number;
    name: string;
    description: string;
    price: number;
    imagesFileNames: string[];
    reviews?: ProductReview[];
}
