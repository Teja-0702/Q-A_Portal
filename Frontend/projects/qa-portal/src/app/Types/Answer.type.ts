import { User } from "./User.type";

export interface Answer {
    id: number;
    content:string;
    user:User;
}