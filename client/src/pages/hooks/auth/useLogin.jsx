import API from "../../../Axios";

export const useLogin = () => {
    const login = async (params) => {
        try {
            const res = await API.post("/login",params,{withCredentials: true})
            return res.data;
        }catch(err) {
            throw err;
        }
    }
    return {login}
}