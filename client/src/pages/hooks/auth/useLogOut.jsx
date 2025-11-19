import { useNavigate } from "react-router-dom";
import API from "../../../Axios";

export const useLogOut = () => {
    const logout = async () => {
        try {   
            await API.post("logout",{},{withCredentials: true})
            window.location.href = "/login"
        }catch(err) {
            throw err;
        }
    }

    return {logout}
}