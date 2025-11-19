import { useState } from "react";
import API from "../../../Axios";

export const useCurrentUser = () => {
    const [user,setUser] = useState(null)
    const getCurrentUser = async () => {
        try {
            const res = await API.get("/get_current_user",{withCredentials: true})
            setUser(res.data)
        }
        catch(err) {
            throw err;
        }
    }

    return {getCurrentUser,user}
}