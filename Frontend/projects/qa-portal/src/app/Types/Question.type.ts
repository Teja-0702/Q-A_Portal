import { User } from "./User.type";

export interface Question {
    id: number;
    content:string;
    isOpen:boolean
    user:User;
}
    