import { User } from './user.interface';

export interface ProductReview {
    id: number;
    rating: number;
    comment: string;
    datePosted: Date;
    productId: number;
    userId: number;
    user?: User;
}
