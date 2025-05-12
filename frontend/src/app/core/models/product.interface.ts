import { Category } from './category.interface';
import { ProductImage } from './product-image.interface';
import { ProductReview } from './product-review.interface';
import { ProductSpecification } from './product-specification.interface';

export interface Product {
    id: number;
    name: string;
    description: string;
    price: number;
    brand: string;
    model: string;
    stock: number;
    categoryId: number;
    category?: Category;
    images?: ProductImage[];
    specifications?: ProductSpecification[];
    reviews?: ProductReview[];
    isFeatured?: boolean;
    rating?: number;
}
